// Replays the idle animation (tail wag) when the cat is pressed
const cat = document.querySelector("button.pixel-cat");
if (cat) {
  cat.addEventListener("click", () => {
    cat.classList.remove("pixel-cat--idle");
    void cat.offsetWidth; // forces a reflow so the animation can start again
    cat.classList.add("pixel-cat--idle");
  });
}