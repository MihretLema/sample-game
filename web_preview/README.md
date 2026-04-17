Web UI Mockup — run instructions

Open a terminal and serve the `web_preview` folder locally.

Option 1: Python 3 simple server (recommended)

cd "web_preview"
python3 -m http.server 8000

Open http://localhost:8000 in your browser.

Option 2: Node (http-server)

npm install -g http-server
cd "web_preview"
http-server -p 8000

This mockup previews colors, HUD, traffic light UX and simple interactions — not the full Unity game. Use it to iterate on UI before updating Unity assets.