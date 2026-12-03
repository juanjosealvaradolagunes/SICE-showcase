# Copyright (c) 2026 Juan Jose Alvarado Lagunes.
import html
import os
import queue
import re
import subprocess
import threading
import unittest
from concurrent.futures import ThreadPoolExecutor
from html.parser import HTMLParser
from http.cookiejar import CookieJar
from pathlib import Path
from urllib.error import HTTPError
from urllib.parse import urlencode
from urllib.request import HTTPCookieProcessor, ProxyHandler, build_opener

PROYECTO = Path(__file__).resolve().parents[1] / "src" / "Sice.Server"


class Formulario(HTMLParser):
    def __init__(self):
        super().__init__()
        self.verificacion = None

    def handle_starttag(self, tag, attrs):
        campos = dict(attrs)
        if tag == "input" and campos.get("name") == "__RequestVerificationToken":
            self.verificacion = campos["value"]


class FlujoWeb(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        dll = Path(os.environ.get("AULA_DLL", PROYECTO / "bin/Release/net10.0/Sice.Server.dll"))
        if not dll.is_file():
            raise RuntimeError("Compila la solución en Release antes de ejecutar las pruebas.")
        entorno = dict(os.environ, Demo__CupoPorCurso="3", ASPNETCORE_ENVIRONMENT="Development")
        cls.servidor = subprocess.Popen(
            ["dotnet", str(dll.resolve()), "--urls", "http://127.0.0.1:0"],
            cwd=PROYECTO, env=entorno, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
            text=True, encoding="utf-8", errors="replace",
        )
        cls.addClassCleanup(cls.detener)
        direcciones = queue.Queue()

        def leer_salida():
            for linea in cls.servidor.stdout:
                direccion = re.search(r"Now listening on: (http://127[.]0[.]0[.]1:[0-9]+)", linea)
                if direccion:
                    direcciones.put(direccion.group(1))

        cls.lector = threading.Thread(target=leer_salida, daemon=True)
        cls.lector.start()
        cls.url = direcciones.get(timeout=20)

    @classmethod
    def detener(cls):
        cls.servidor.terminate()
        try:
            cls.servidor.wait(timeout=5)
        except subprocess.TimeoutExpired:
            cls.servidor.kill()
            cls.servidor.wait()
        cls.lector.join(timeout=5)
        cls.servidor.stdout.close()

    def cliente(self):
        return build_opener(ProxyHandler({}), HTTPCookieProcessor(CookieJar()))

    def solicitar(self, curso, alias, verificar=True):
        cliente = self.cliente()
        with cliente.open(self.url, timeout=10) as respuesta:
            formulario = Formulario()
            formulario.feed(respuesta.read().decode())
        datos = {"Codigo": curso, "Alias": alias}
        if verificar:
            self.assertIsNotNone(formulario.verificacion)
            datos["__RequestVerificationToken"] = formulario.verificacion
        try:
            respuesta = cliente.open(self.url, urlencode(datos).encode(), timeout=10)
        except HTTPError as error:
            respuesta = error
        with respuesta:
            return respuesta.status, respuesta.url, html.unescape(respuesta.read().decode())

    def test_catalogo_y_estilos(self):
        cliente = self.cliente()
        with cliente.open(self.url) as respuesta:
            pagina = html.unescape(respuesta.read().decode())
            for titulo in ["Cartografía de bolsillo", "Laboratorio de color", "Diseño de archivos personales"]:
                self.assertIn(titulo, pagina)
        with cliente.open(self.url + "/aula.css") as respuesta:
            self.assertEqual(respuesta.headers.get_content_type(), "text/css")

    def test_alta_confirmacion_y_duplicado(self):
        estado, url, pagina = self.solicitar("mapas", "Nube Azul")
        self.assertEqual(estado, 200)
        self.assertIn("/confirmacion/", url)
        self.assertIn("Nube Azul", pagina)
        self.assertIn("Cartografía de bolsillo", pagina)
        estado, _, pagina = self.solicitar("mapas", " nube azul ")
        self.assertEqual(estado, 422)
        self.assertIn("ya tiene una solicitud", pagina)

    def test_entrada_invalida(self):
        for curso, alias in [("mapas", "!"), ("inexistente", "Brisa")]:
            with self.subTest(curso=curso):
                self.assertEqual(self.solicitar(curso, alias)[0], 422)

    def test_peticion_sin_verificacion(self):
        self.assertEqual(self.solicitar("archivo", "Sol", verificar=False)[0], 400)

    def test_confirmacion_desconocida(self):
        with self.assertRaises(HTTPError) as fallo:
            self.cliente().open(self.url + "/confirmacion/00000000-0000-0000-0000-000000000000")
        self.assertEqual(fallo.exception.code, 404)
        fallo.exception.close()

    def test_periodo_del_portal_y_contratos_paginados(self):
        import json
        cliente = self.cliente()
        with cliente.open(self.url) as respuesta:
            self.assertIn("Temporada de muestra", respuesta.read().decode())
        with cliente.open(self.url + "/api/catalogo?pagina=2") as respuesta:
            pagina = json.load(respuesta)
        self.assertEqual((pagina["totalCount"], pagina["totalPages"]), (3, 2))
        self.assertEqual([c["clave"] for c in pagina["items"]], ["archivo"])
        with self.assertRaises(HTTPError) as error:
            cliente.open(self.url + "/api/catalogo?pagina=0")
        with error.exception as respuesta:
            self.assertEqual(respuesta.code, 400)
            self.assertEqual(json.load(respuesta)["code"], "validation_error")

    def test_cupo_concurrente(self):
        with ThreadPoolExecutor(max_workers=6) as pool:
            resultados = list(pool.map(lambda n: self.solicitar("color", f"Grupo {n}")[0], range(6)))
        self.assertEqual(sorted(resultados), [200, 200, 200, 422, 422, 422])


if __name__ == "__main__":
    unittest.main(verbosity=2)
