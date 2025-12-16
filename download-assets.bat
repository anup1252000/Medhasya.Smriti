@echo off
REM Create necessary directories
mkdir "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\bootstrap" 2>nul
mkdir "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\bootstrap-icons" 2>nul
mkdir "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\signalr" 2>nul
mkdir "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\fonts" 2>nul

echo Creating placeholder files for Bootstrap CSS...
(
echo /* Bootstrap 5.3.0 CSS - Placeholder for local copy */
echo /* Download full version from https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css */
) > "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\bootstrap\bootstrap.min.css"

echo Creating placeholder for Bootstrap JS...
(
echo /* Bootstrap 5.3.0 Bundle - Placeholder for local copy */
echo /* Download full version from https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js */
) > "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\bootstrap\bootstrap.bundle.min.js"

echo Creating placeholder for Bootstrap Icons CSS...
(
echo /* Bootstrap Icons 1.11.0 CSS - Placeholder for local copy */
echo /* Download full version from https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css */
echo .bi::before { content: ""; }
) > "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\bootstrap-icons\bootstrap-icons.min.css"

echo Creating SignalR JS files...
(
echo /* SignalR 8.0.0 - Placeholder for local copy */
echo /* Download from https://cdn.jsdelivr.net/npm/@microsoft/signalr@8.0.0/signalr.min.js */
echo var signalR = {};
) > "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\signalr\signalr.min.js"

(
echo /* SignalR MessagePack Protocol 8.0.0 - Placeholder */
echo /* Download from https://cdn.jsdelivr.net/npm/@microsoft/signalr-protocol-msgpack@8.0.0/signalr-protocol-msgpack.min.js */
echo var signalRMsgPack = {};
) > "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\lib\signalr\signalr-protocol-msgpack.min.js"

echo Creating fonts CSS...
(
echo /* Segoe UI Font Face Definition */
echo @font-face {
echo   font-family: 'Segoe UI';
echo   src: local('Segoe UI'), sans-serif;
echo   font-weight: normal;
echo   font-style: normal;
echo }
) > "C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web\wwwroot\fonts\segoe-ui.css"

echo.
echo All placeholder files created successfully!
echo.
echo IMPORTANT: Replace these placeholder files with actual downloads:
echo.
echo 1. Bootstrap CSS:
echo    curl -o "wwwroot\lib\bootstrap\bootstrap.min.css" https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css
echo.
echo 2. Bootstrap JS:
echo    curl -o "wwwroot\lib\bootstrap\bootstrap.bundle.min.js" https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js
echo.
echo 3. Bootstrap Icons:
echo    curl -o "wwwroot\lib\bootstrap-icons\bootstrap-icons.min.css" https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css
echo.
echo 4. Bootstrap Icons Font:
echo    curl -o "wwwroot\lib\bootstrap-icons\bootstrap-icons.woff2" https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/fonts/bootstrap-icons.woff2
echo.
echo 5. SignalR:
echo    curl -o "wwwroot\lib\signalr\signalr.min.js" https://cdn.jsdelivr.net/npm/@microsoft/signalr@8.0.0/signalr.min.js
echo.
echo 6. SignalR MessagePack:
echo    curl -o "wwwroot\lib\signalr\signalr-protocol-msgpack.min.js" https://cdn.jsdelivr.net/npm/@microsoft/signalr-protocol-msgpack@8.0.0/signalr-protocol-msgpack.min.js
echo.
pause
