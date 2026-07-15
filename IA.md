# IA.md — Uso de Inteligencia Artificial

Este laboratorio se desarrolló con apoyo de **Claude** (Anthropic) como asistente de programación.


## Alcance del uso de IA

Se usó Claude como apoyo puntual durante el desarrollo de la API REST: se le mostraron partes del
código base de Shortly ya existente (entidades, repositorios, servicios, el endpoint de redirección)
y se le consultó cómo extenderlo siguiendo las mismas convenciones, en vez de pedirle que generara
todo de una sola vez.

## Prompts principales

En vez de un solo prompt que generara todo, el desarrollo fue iterativo: se le fueron haciendo
preguntas puntuales a Claude sobre partes específicas del código ya existente y sobre cómo extenderlo,
por ejemplo:

"¿Qué debería usar como identificador en `GET/DELETE /api/urls/{id}`: el Id numérico de la base de
> datos o el shortUrl? ¿Cuál es más apropiado para un acortador de URLs?"

> "Como no hay autenticación en esta entrega, ¿a qué usuario le asigno los links creados por la API?"

## Verificación

El código fue revisado manualmente línea por línea (balance de llaves, firmas de métodos, uso de
`Results.*`, atributos `Xml*`) ya que el sandbox de desarrollo no tuvo acceso a `nuget.org` para
restaurar paquetes y compilar el proyecto completo. Se recomienda ejecutar `dotnet build` y probar.
