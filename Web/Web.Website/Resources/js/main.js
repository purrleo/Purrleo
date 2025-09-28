class CustomElement {
    constructor(id) {
        this.DOMElement = document.getElementById(id);
    }
    addClass(className) {
        if (!this.DOMElement.classList.contains(className)) {
            this.DOMElement.classList.add(className);
        }
    }
    removeClass(className) {
        if (this.DOMElement.classList.contains(className)) {
            this.DOMElement.classList.remove(className);
        }
    }
}
class DatePickerElement extends CustomElement {
    #dayInput;
    #monthPicker;
    #yearInput;
    constructor(id, monthPicker) {
        super(id);
        this.#dayInput = this.DOMElement.querySelector('.dayInput');
        this.#monthPicker = monthPicker;
        this.#yearInput = this.DOMElement.querySelector('.yearInput');
    }
    getDate() {
        const day = parseInt(this.#dayInput.value);
        const month = parseInt(this.#monthPicker.get());
        const year = parseInt(this.#yearInput.value);
        if (!day || !month || !year) {
            return null;
        }
        return new Date(year, month - 1, day, 0, 0, 0, 0);
    }
    getIsoString() {
        const date = this.getDate();
        if (!date) {
            return null;
        }
        const pad = (n) => String(n).padStart(2, '0');
        const year = date.getFullYear();
        const month = pad(date.getMonth() + 1);
        const day = pad(date.getDate());
        const hours = pad(date.getHours());
        const minutes = pad(date.getMinutes());
        const seconds = pad(date.getSeconds());
        return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}`;
    }
    setIsoString(isoDateString) {
        const date = new Date(isoDateString);
        this.setDate(date);
    }
    setDate(date) {
        const day = date.getDate();
        const month = date.getMonth() + 1;
        const year = date.getFullYear();
        this.setComponents(day, month, year);
    }
    setComponents(day, month, year) {
        this.#dayInput.value = day;
        this.#monthPicker.set(month);
        this.#yearInput.value = year;
    }
}
class PickerElement extends CustomElement {
    #pickerData;
    #picked = false;
    #open = false;
    #selectedIndex = 0;
    #listLabelElement;
    #staticListLabel;
    constructor(id, pickerData, staticListLabel = false) {
        super(id);
        this.#pickerData = pickerData;
        this.#listLabelElement = this.DOMElement.querySelector('.pickerListLabel');
        this.#staticListLabel = staticListLabel;
    }
    set(value) {
        if (!this.#picked) {
            this.addClass('picked');
            this.#picked = true;
        }
        for (let i0 = 0; i0 < this.#pickerData.length; i0++) {
            if (value === this.#pickerData[i0].value) {
                this.#selectedIndex = i0;
                if (this.#staticListLabel === false) this.#listLabelElement.textContent = this.#pickerData[i0].label;
                return;
            }
        }
    }
    get() {
        if (this.#picked) {
            return this.#pickerData[this.#selectedIndex].value;
        }
        else {
            return null;
        }
    }
    open() {
        const otherPickers = window.Environment.getAllPickers();
        if (otherPickers) {
            otherPickers.forEach(otherPicker => {
                if (otherPicker !== this) {
                    otherPicker.close();
                }
            });
        }
        if (this.#open === false) {
            this.#open = true;
            this.addClass('open');
        }
    }
    close() {
        if (this.#open === true) {
            this.#open = false;
            this.removeClass('open');
        }
    }
}
class NavigationExpanderElement extends CustomElement {
    #docElement;
    constructor(id) {
        super(id);
        this.#docElement = document.getElementById('html');
    }
    open() {
        if (!this.#docElement.classList.contains('navigation-expander-no-scroll')) {
            html.classList.add('navigation-expander-no-scroll');
        }
        this.addClass('open');
    }
    close() {
        if (this.#docElement.classList.contains('navigation-expander-no-scroll')) {
            html.classList.remove('navigation-expander-no-scroll');
        }
        this.removeClass('open');
    }
}
class RadioButtonGroupElement extends CustomElement {
    getValue(groupName) {
        const radios = document.getElementsByName(groupName);
        radios.forEach((radio) => {
            if (radio.checked) {
                return radio.value;
            }
        });
        return null;
    }
    setValue(groupName, value) {
        const radios = document.getElementsByName(groupName);
        radios.forEach((radio) => {
            radio.checked = radio.value === value;
        });
    }
}
class SlideShowElement extends CustomElement {
    getCurrentIndex(slides) {
        for (let i0 = 0; i0 < slides.length; i0++) {
            if (slides[i0].classList.contains('active')) {
                return i0;
            }
        }
        return 0;
    }
    setSlide(slides, slideIndex) {
        for (let i0 = 0; i0 < slides.length; i0++) {
            const slide = slides[i0];
            if (i0 === slideIndex) {
                slide.classList.remove('fade');
                slide.classList.add('active');
                slide.classList.add('fade');
            }
            else {
                slide.classList.remove('active');
            }
        }
    }
    nextSlide(id) {
        const slides = document.querySelectorAll(`#${id} > .slideshow-slide`);
        const currentIndex = this.getCurrentIndex(slides);
        const nextIndex = currentIndex === slides.length - 1 ? 0 : currentIndex + 1;
        setSlide(slides, nextIndex);
    }
    lastSlide(id) {
        const slides = document.querySelectorAll(`#${id} > .slideshow-slide`);
        const currentIndex = this.getCurrentIndex(slides);
        const lastIndex = currentIndex === 0 ? slides.length - 1 : currentIndex - 1;
        setSlide(slides, lastIndex);
    }
}
class Environment {
    #pickers;
    #fadeInObserver;
    #noThresholdFadeInObserver;
    #fetching = false;
    constructor({ actionKey, actionType, clientType, domain, language, redirect, theme, version }) {
        this.ActionKey = actionKey,
        this.ActionType = actionType,
        this.ClientType = clientType;
        this.Domain = domain;
        this.Language = language;
        this.Redirect = redirect;
        this.Theme = theme;
        this.Version = version;
    }
    addPickers(addedPickers) {
        if (this.#pickers) {
            addedPickers.forEach((addedPicker) => {
                if (!this.#pickers.contains(addedPicker)) {
                    this.#pickers.add(addedPicker);
                }
            });
        }
        else {
            this.#pickers = addedPickers;
        }
    }
    dispatchEvent(name) {
        const event = new Event(name);
        document.dispatchEvent(event);
    }
    getAllPickers() {
        return this.#pickers;
    }
    getDefaultTarget(useRedirect = false) {
        if (this.Redirect && useRedirect) {
            return `${this.Domain}/${this.Redirect}`;
        }
        else {
            return this.Domain;
        }
    }
    initializeFadeInObserver(wait = 250) {
        window.requestAnimationFrame(() => {
            window.setTimeout(() => {
                const elements = document.querySelectorAll(".fade-in");
                this.#fadeInObserver = new IntersectionObserver(
                    (entries, fadeInObserver) => {
                        entries.forEach(entry => {
                            if (entry.isIntersecting) {
                                entry.target.classList.add("faded-in");
                                fadeInObserver.unobserve(entry.target);
                            }
                        });
                    },
                    { threshold: 0.1 }
                );
                elements.forEach(el => this.#fadeInObserver.observe(el));
                const noThresholdElements = document.querySelectorAll(".fade-in-no-threshold");
                this.#noThresholdFadeInObserver = new IntersectionObserver(
                    (entries, fadeInObserver) => {
                        entries.forEach(entry => {
                            if (entry.isIntersecting) {
                                entry.target.classList.add("faded-in");
                                fadeInObserver.unobserve(entry.target);
                            }
                        });
                    },
                    { threshold: 0.0 }
                );
                noThresholdElements.forEach(el => this.#noThresholdFadeInObserver.observe(el))
            }, wait);
        });
    }
    isFetching() {
        return this.#fetching;
    }
    navigateForm(form, redirect = null) {
        let url;
        if (redirect) {
            url = `${this.Domain}/get-form?form=${form}&redirect=${encodeURIComponent(redirect)}&version=${this.Version}`;
        }
        else {
            url = `${this.Domain}/get-form?form=${form}&version=${this.Version}`;
        }
        window.location = url;
    }
    navigate(url = null, useRedirect = false) {
        if (url) {
            window.location.href = url;
        }
        else {
            window.location.href = this.getDefaultTarget(useRedirect);
        }
    }
    newTab(url) {
        window.open(url, '_blank');
    }
    removePickers(removedPickers) {
        removedPickers.forEach((removedPicker) => {
            if (this.#pickers.contains(removedPicker)) {
                this.#pickers.remove(removedPicker);
            }
        });
    }
    scrollToElement(elementId) {
        const element = document.getElementById(elementId);
        const elementTop = element.getBoundingClientRect().top + window.scrollY;
        window.scrollTo({ top: elementTop, behavior: "smooth" });
    }
    setLanguage(language) {
        this.setSettingsCookie('language', language);
        location.reload();
    }
    setSettingsCookie(key, value) {
        document.cookie = `${key}=${value}; path=/;`;
    }
    setTheme(theme) {
        this.setSettingsCookie('theme', theme);
        location.reload();
    }
    startFetching() {
        if (this.#fetching) {
            return false;
        }
        this.#fetching = true;
        return true;
    }
    stopFetching() {
        if (!this.#fetching) {
            return false;
        }
        this.#fetching = false;
        return true;
    }
}
document.addEventListener('DOMContentLoaded', () => {
    Object.defineProperty(window, 'Environment', {
        value: new Environment(window.environmentParams),
        writable: false
    });
    window.Environment.dispatchEvent('EnvironmentLoaded');
});