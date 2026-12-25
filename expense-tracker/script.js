const form = document.getElementById("form");
const list = document.getElementById("list");
const bars = document.getElementById("bars");
const emptyMsg = document.getElementById("empty");
const budgetInput = document.getElementById("budget");
let expenses = read("expenses", []);
budgetInput.value = read("budget", 10000);

function read(key, fallback) {
  try { const v = JSON.parse(localStorage.getItem(key)); return v === null ? fallback : v; } catch (e) { return fallback; }
}
function write(key, value) {
  try { localStorage.setItem(key, JSON.stringify(value)); } catch (e) { /* saving is optional */ }
}
const money = n => "Rs " + Number(n).toLocaleString("en-IN");

function render() {
  const total = expenses.reduce((sum, e) => sum + e.amount, 0);
  const left = Number(budgetInput.value) - total;
  document.getElementById("total").textContent = money(total);
  const leftEl = document.getElementById("left");
  leftEl.textContent = money(left);
  leftEl.classList.toggle("over", left < 0);

  const byCat = {};
  expenses.forEach(e => { byCat[e.category] = (byCat[e.category] || 0) + e.amount; });
  const max = Math.max(1, ...Object.values(byCat));
  bars.innerHTML = "";
  Object.entries(byCat).sort((a, b) => b[1] - a[1]).forEach(([cat, amt]) => {
    const row = document.createElement("div");
    row.className = "bar";
    row.innerHTML = '<span></span><div class="track"><div class="fill"></div></div><strong></strong>';
    row.children[0].textContent = cat;
    row.querySelector(".fill").style.width = (amt / max * 100) + "%";
    row.children[2].textContent = money(amt);
    bars.appendChild(row);
  });

  list.innerHTML = "";
  emptyMsg.hidden = expenses.length > 0;
  expenses.slice().reverse().forEach(e => {
    const li = document.createElement("li");
    const info = document.createElement("div");
    info.textContent = e.note || e.category;
    const small = document.createElement("small");
    small.textContent = e.category + " | " + e.date;
    info.appendChild(small);
    const right = document.createElement("div");
    right.textContent = money(e.amount) + " ";
    const del = document.createElement("button");
    del.textContent = "Delete";
    del.addEventListener("click", () => { expenses = expenses.filter(x => x.id !== e.id); write("expenses", expenses); render(); });
    right.appendChild(del);
    li.append(info, right);
    list.appendChild(li);
  });
}
form.addEventListener("submit", ev => {
  ev.preventDefault();
  const amount = Number(document.getElementById("amount").value);
  if (!(amount > 0)) return;
  expenses.push({ id: Date.now(), amount, category: document.getElementById("category").value, note: document.getElementById("note").value.trim(), date: new Date().toLocaleDateString("en-GB") });
  write("expenses", expenses);
  form.reset();
  render();
});
budgetInput.addEventListener("input", () => { write("budget", Number(budgetInput.value)); render(); });
document.getElementById("budgetForm").addEventListener("submit", e => e.preventDefault());
render();
