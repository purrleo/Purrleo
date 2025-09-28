function openPopup(popup) {
    const backdrop = document.getElementById(popup + 'Backdrop');
    const content = document.getElementById(popup + 'Content');
    backdrop.classList.add('active');
    content.classList.add('active');
}
function closePopup(popup) {
    const backdrop = document.getElementById(popup + 'Backdrop');
    const content = document.getElementById(popup + 'Content');
    backdrop.classList.remove('active');
    content.classList.remove('active');
}
function handleLayoutScrolled(event) {
    const scrollHeight = window.scrollY;
    const headerBar = document.getElementById('navigationBar');
    if (curScrollHeight != null) {
        if (scrollHeight < curScrollHeight - window.innerHeight * 0.1) {
            headerBar.classList.remove('hidden');
            curScrollHeight = scrollHeight;
        }
        else if (scrollHeight > curScrollHeight + window.innerHeight * 0.1) {
            headerBar.classList.add('hidden');
            curScrollHeight = scrollHeight;
        }
    }
    else {
        curScrollHeight = scrollHeight;
    }
}
setRadioButtonGroupValue('themeRadioButtonGroup', selectedTheme);
setRadioButtonGroupValue('languageRadioButtonGroup', selectedLanguage);
const themeRadioInputs = document.getElementsByName('themeRadioButtonGroup');
themeRadioInputs.forEach(radio => {
    radio.addEventListener('change', onThemeChange);
});
const languageRadioInputs = document.getElementsByName('languageRadioButtonGroup');
languageRadioInputs.forEach(radio => {
    radio.addEventListener('change', onLanguageChange);
});
window.onload = () => {
    const navBar = document.getElementById('navigationBar');
    viewDocker.style.paddingTop = `${navBar.offsetHeight}px`;
}