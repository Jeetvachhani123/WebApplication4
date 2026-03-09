const button = document.querySelector('#loginbtn');
const canvas = document.querySelector('#confetti');

const jsConfetti = new JSConfetti();

button.addEventListener('click', () => {
    jsConfetti.addConfetti()
        .then(() => books.aspx)
})