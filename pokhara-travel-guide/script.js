const places = [
  { id: 1, name: "Phewa Lake", cat: "Lake", time: "2 to 3 hours", tip: "Rent a boat and visit the Tal Barahi temple on the island." },
  { id: 2, name: "Sarangkot", cat: "Viewpoint", time: "Early morning", tip: "Go before sunrise for views of the Annapurna range." },
  { id: 3, name: "World Peace Pagoda", cat: "Culture", time: "2 hours", tip: "Cross the lake by boat, then walk up through the forest." },
  { id: 4, name: "Begnas Lake", cat: "Lake", time: "Half day", tip: "Quieter than Phewa and good for a calm afternoon." },
  { id: 5, name: "Davis Falls", cat: "Culture", time: "1 hour", tip: "The water flows into an underground channel." },
  { id: 6, name: "Gupteshwor Mahadev Cave", cat: "Culture", time: "1 hour", tip: "Visit it together with Davis Falls, as they are across the road." },
  { id: 7, name: "Paragliding", cat: "Adventure", time: "Half day", tip: "Book with a registered company and check the weather first." },
  { id: 8, name: "International Mountain Museum", cat: "Culture", time: "2 hours", tip: "Learn about the Himalayas and the people who climb them." }
];
const colors = { Lake: "#1d7a86", Viewpoint: "#e8a33d", Culture: "#8a5a9e", Adventure: "#c2502e" };
const cards = document.getElementById("cards");
const planList = document.getElementById("planList");
const empty = document.getElementById("empty");
const total = document.getElementById("total");
let filter = "all";
let plan = load();

function load() {
  try { return JSON.parse(localStorage.getItem("pokharaPlan")) || []; } catch (e) { return []; }
}
function save() {
  try { localStorage.setItem("pokharaPlan", JSON.stringify(plan)); } catch (e) { /* storage is optional */ }
}
function renderCards() {
  cards.innerHTML = "";
  places.filter(p => filter === "all" || p.cat === filter).forEach(p => {
    const card = document.createElement("article");
    card.className = "card";
    const added = plan.includes(p.id);
    card.innerHTML = '<div class="band" style="background:' + colors[p.cat] + '"></div><div class="body"><span class="tag">' + p.cat + '</span><h3></h3><p class="meta"></p><p></p><button></button></div>';
    card.querySelector("h3").textContent = p.name;
    card.querySelector(".meta").textContent = "Time needed: " + p.time;
    card.querySelectorAll("p")[1].textContent = p.tip;
    const btn = card.querySelector("button");
    btn.textContent = added ? "In your plan" : "Add to plan";
    btn.disabled = added;
    btn.addEventListener("click", () => { plan.push(p.id); save(); renderAll(); });
    cards.appendChild(card);
  });
}
function renderPlan() {
  planList.innerHTML = "";
  empty.hidden = plan.length > 0;
  plan.forEach(id => {
    const p = places.find(x => x.id === id);
    const li = document.createElement("li");
    const span = document.createElement("span");
    span.textContent = p.name + " (" + p.time + ")";
    const rm = document.createElement("button");
    rm.textContent = "Remove";
    rm.addEventListener("click", () => { plan = plan.filter(x => x !== id); save(); renderAll(); });
    li.append(span, rm);
    planList.appendChild(li);
  });
  total.textContent = plan.length ? plan.length + " stops planned." : "";
}
function renderAll() { renderCards(); renderPlan(); }
document.querySelectorAll(".chip").forEach(chip => chip.addEventListener("click", () => {
  filter = chip.dataset.cat;
  document.querySelectorAll(".chip").forEach(c => c.classList.toggle("active", c === chip));
  renderCards();
}));
document.getElementById("clearPlan").addEventListener("click", () => { plan = []; save(); renderAll(); });
renderAll();
