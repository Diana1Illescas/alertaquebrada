# Diana - rama feature/ingesta-riesgo
Copia el CONTENIDO de esta carpeta dentro de AlertaQuebrada.Api/:
- Models/Modelos.cs
- Services/OpenMeteoClient.cs
- Services/RiskEngine.cs
- Program.cs  (REEMPLAZA el existente; deja los comentarios "// === ... ===")

Probar:  cd AlertaQuebrada.Api && dotnet run
Abrir:   http://localhost:PUERTO/api/riesgo  y  .../api/riesgo?simular=true

Subir:
  git add . && git commit -m "feat: ingesta Open-Meteo y motor de riesgo" && git push
Luego PR a main, merge, y avisar al grupo.
