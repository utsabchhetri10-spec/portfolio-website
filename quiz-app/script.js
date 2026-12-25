const questions = [
  { q: "Which tag holds the main heading of a page?", options: ["<h1>", "<head>", "<title>", "<header>"], answer: 0 },
  { q: "Which CSS property changes the text colour?", options: ["font-style", "color", "background", "text-align"], answer: 1 },
  { q: "Which method adds an item to the end of an array in JavaScript?", options: ["pop()", "shift()", "push()", "slice()"], answer: 2 },
  { q: "What does CSS Flexbox mainly help with?", options: ["Saving data", "Laying out items in a row or column", "Sending email", "Running Python"], answer: 1 },
  { q: "Which command saves your changes in a Git repository?", options: ["git commit", "git clone", "git status", "git init"], answer: 0 }
];

const progress = document.getElementById("progress");
const questionEl = document.getElementById("question");
const optionsEl = document.getElementById("options");
const feedback = document.getElementById("feedback");
const nextBtn = document.getElementById("next");
const quiz = document.getElementById("quiz");
const result = document.getElementById("result");

let index = 0;
let score = 0;

function showQuestion() {
  const current = questions[index];
  progress.textContent = "Question " + (index + 1) + " of " + questions.length;
  questionEl.textContent = current.q;
  feedback.textContent = "";
  nextBtn.hidden = true;
  optionsEl.innerHTML = "";

  current.options.forEach((text, i) => {
    const button = document.createElement("button");
    button.className = "option";
    button.textContent = text;
    button.addEventListener("click", () => choose(i));
    optionsEl.appendChild(button);
  });
}

function choose(i) {
  const current = questions[index];
  const buttons = optionsEl.querySelectorAll("button");
  buttons.forEach((b) => (b.disabled = true));
  buttons[current.answer].classList.add("correct");

  if (i === current.answer) {
    score++;
    feedback.textContent = "Correct.";
  } else {
    buttons[i].classList.add("wrong");
    feedback.textContent = "Not quite. The right answer is highlighted.";
  }
  nextBtn.textContent = index === questions.length - 1 ? "See my score" : "Next question";
  nextBtn.hidden = false;
}

nextBtn.addEventListener("click", () => {
  index++;
  if (index < questions.length) {
    showQuestion();
  } else {
    showResult();
  }
});

function showResult() {
  quiz.hidden = true;
  result.hidden = false;
  document.getElementById("score").textContent = "You scored " + score + " out of " + questions.length;
  document.getElementById("message").textContent =
    score === questions.length ? "Perfect score." :
    score >= 3 ? "Good work. Review the ones you missed." :
    "Keep practising and try again.";
}

document.getElementById("restart").addEventListener("click", () => {
  index = 0;
  score = 0;
  result.hidden = true;
  quiz.hidden = false;
  showQuestion();
});

showQuestion();
