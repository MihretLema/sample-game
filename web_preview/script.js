const coinsEl = document.getElementById("coins");
const starsEl = document.getElementById("stars");
const voiceText = document.getElementById("voiceText");
const player = document.getElementById("player");
const vehicle = document.getElementById("vehicle");
const lightRed = document.getElementById("light-red");
const lightYellow = document.getElementById("light-yellow");
const lightGreen = document.getElementById("light-green");

let coins = 0,
  stars = 0,
  badges = [];
let lane = 1; // 0 left,1 center,2 right
const lanePositions = ["12%", "42%", "72%"];

function updateHUD() {
  coinsEl.textContent = coins;
  starsEl.textContent = stars;
}

function setLight(color) {
  lightRed.classList.toggle("off", color !== "red");
  lightYellow.classList.toggle("off", color !== "yellow");
  lightGreen.classList.toggle("off", color !== "green");
  if (color === "red") speak("Stop at the red light");
  if (color === "green") speak("Green light — you may go");
}

function speak(text) {
  voiceText.textContent = text;
  if (window.speechSynthesis) {
    const u = new SpeechSynthesisUtterance(text);
    u.lang = "en-US";
    u.rate = 0.95;
    window.speechSynthesis.cancel();
    window.speechSynthesis.speak(u);
  }
}

function changeLane(dir) {
  lane = Math.max(0, Math.min(2, lane + dir));
  player.style.left = lanePositions[lane];
  // vehicle moves opposite lane as playful demo
  vehicle.style.left = lanePositions[(lane + 2) % 3];
}

function jump() {
  player.style.bottom = "160px";
  player.classList.add("jumper");
  setTimeout(() => {
    player.style.bottom = "92px";
    player.classList.remove("jumper");
  }, 420);
}

function slide() {
  player.style.bottom = "66px";
  player.classList.add("slider");
  setTimeout(() => {
    player.style.bottom = "92px";
    player.classList.remove("slider");
  }, 700);
}

function crossAtZebra() {
  if (!lightGreen.classList.contains("off")) {
    coins += 5;
    stars += 1;
    badges.push("SafeCross");
    updateHUD();
    speak("Great job crossing safely");
  } else {
    coins = Math.max(0, coins - 1);
    updateHUD();
    speak("Wait for green before crossing");
  }
}

// Buttons
document
  .getElementById("btn-left")
  .addEventListener("click", () => changeLane(-1));
document
  .getElementById("btn-right")
  .addEventListener("click", () => changeLane(1));
document.getElementById("btn-jump").addEventListener("click", jump);
document.getElementById("btn-slide").addEventListener("click", slide);

document
  .getElementById("btn-red")
  .addEventListener("click", () => setLight("red"));
document
  .getElementById("btn-green")
  .addEventListener("click", () => setLight("green"));
document.getElementById("btn-cross").addEventListener("click", crossAtZebra);

// Initial state
setLight("green");
updateHUD();

// Keyboard for quick testing
window.addEventListener("keydown", (e) => {
  if (e.key === "ArrowLeft") changeLane(-1);
  if (e.key === "ArrowRight") changeLane(1);
  if (e.key === "ArrowUp") jump();
  if (e.key === "ArrowDown") slide();
});

// Animate vehicle moving across lanes periodically
let vehicleTimer = 0;
function animateVehicle(dt = 0) {
  vehicleTimer += dt;
  if (vehicleTimer > 1800) {
    const target = Math.floor(Math.random() * 3);
    vehicle.style.left = lanePositions[target];
    vehicleTimer = 0;
  }
  requestAnimationFrame(() => animateVehicle(1000 / 60));
}
requestAnimationFrame(() => animateVehicle(1000 / 60));

// Confetti effect for rewards
function burstConfetti(count = 28) {
  const container = document.getElementById("confetti");
  if (!container) return;
  for (let i = 0; i < count; i++) {
    const el = document.createElement("div");
    el.className = "piece";
    el.style.background = ["#ffcf56", "#ff6b6b", "#66e08f", "#6bb8ff"][
      Math.floor(Math.random() * 4)
    ];
    el.style.left = 50 + (Math.random() - 0.5) * 60 + "%";
    el.style.top = 20 + Math.random() * 10 + "%";
    el.style.transform = `rotate(${Math.random() * 360}deg)`;
    container.appendChild(el);
    const dx = (Math.random() - 0.5) * 300;
    const dy = 200 + Math.random() * 300;
    el.animate(
      [
        { transform: `translateY(0) rotate(${Math.random() * 360}deg)`, opacity: 1 },
        { transform: `translate(${dx}px, ${dy}px) rotate(${Math.random() * 720}deg)`, opacity: 0 }
      ],
      { duration: 1200 + Math.random() * 800, easing: "cubic-bezier(.165,.84,.44,1)" }
    ).onfinish = () => el.remove();
  }
}

// Hook reward to cross action
const origCross = crossAtZebra;
function decoratedCross() {
  const beforeCoins = coins;
  origCross();
  if (coins > beforeCoins) {
    burstConfetti(22);
  }
}
document.getElementById("btn-cross").removeEventListener("click", crossAtZebra);
document.getElementById("btn-cross").addEventListener("click", decoratedCross);

// Badges modal
document.getElementById("showBadges").addEventListener("click", () => {
  showBadgesModal();
});

function showBadgesModal() {
  const bd = document.createElement("div");
  bd.className = "modal-backdrop";
  const m = document.createElement("div");
  m.className = "modal";
  const h = document.createElement("h3");
  h.textContent = "Your Badges";
  const p = document.createElement("p");
  p.textContent = "Earn badges by following traffic rules.";
  const grid = document.createElement("div");
  grid.className = "badge-grid";
  const list = badges.length ? badges : ["No badges yet"];
  list.forEach((b) => {
    const c = document.createElement("div");
    c.className = "badge-card";
    c.textContent = b;
    grid.appendChild(c);
  });
  const close = document.createElement("button");
  close.textContent = "Close";
  close.className = "action";
  close.addEventListener("click", () => bd.remove());
  m.appendChild(h);
  m.appendChild(p);
  m.appendChild(grid);
  m.appendChild(close);
  bd.appendChild(m);
  document.body.appendChild(bd);
}
