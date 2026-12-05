**Versión Escuadrón 1.5.106** (basada en Chest Counter 1.5.1 de LED-N)

Descarga **`ChestCounter.exe`** abajo y ábrelo. No se instala.

Novedades de 1.5.106: cuenta las Horas del Tesoro finales: hoy viernes 4 de 5:00 a 8:00 p.m. (token ×3, outfit dorado ×30) y el sábado 5 de 10:00 a.m. a 12:20 p.m. (hora de México). Los datos del tesoro ahora se bajan de este repositorio, así que se pueden actualizar sin sacar otra versión.

Novedades de 1.5.105: la ventanita ya no muestra los cofres de cada amigo (siguen en la página); conserva la probabilidad del token.

Novedades de 1.5.104: contesta llamadas de Discord sin salir del juego con **Ctrl+Mayús+A** y recházalas con **Ctrl+Mayús+X** (con el juego en Pantalla completa en ventana).

Novedades de 1.5.103: con la ventanita bloqueada (candado o Ctrl+Mayús+L) el fondo desaparece y solo quedan las letras con contorno; desbloqueada se ve la tarjeta oscura para moverla.

Novedades de 1.5.102: la ventanita sobre el juego tiene un diseño nuevo (tarjeta translúcida estilo Apple) y muestra los cofres de cada amigo y la probabilidad del token del escuadrón (total, semana y hoy).

Novedades de 1.5.101: `escuadron.json` se encuentra junto al programa aunque Windows lo haya renombrado al bajarlo ("ChestCounter (1).exe").

Lo nuevo respecto al original:
- Si junto al `.exe` (o en `%APPDATA%\ChestCounter`) está el archivo **`escuadron.json`**, cada partida contada se manda al servidor del escuadrón: id de la partida, tu cuenta, tus cofres, los de tus compañeros y los tesoros. Nada más (ni repeticiones ni archivos).
- Sin `escuadron.json` funciona igual que el original y no manda nada.
- Las actualizaciones del programa vienen de este fork; los datos de la búsqueda del tesoro (semanas, probabilidades, imágenes) siguen viniendo del proyecto original.

Antes: activa las repeticiones en Fortnite (*Configuración → Juego → Repeticiones → Grabar repeticiones: Activado*).

Windows puede mostrar *"Windows protegió tu PC"* (el exe no está firmado): *Más información → Ejecutar de todas formas*.
