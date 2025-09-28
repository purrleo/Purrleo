class Form {
    #containers;
    #messages;
    #fields;
    #inputs;
    constructor() {
        this.#containers = document.querySelectorAll('.form-container');
        this.#messages = document.querySelectorAll('.form-message');
        this.#fields = document.querySelectorAll('.from-field');
        this.#inputs = document.querySelectorAll(".form-field input");
        this.#inputs.forEach(input => {
            input.addEventListener("keydown", (event) => {
                if (event.key === "Enter") {
                    event.preventDefault();
                    this.submit();
                }
            });
        });
    }
    enableMessage(id, message) {
        const messageElement = document.getElementById(id);
        messageElement.classList.add('active');
        messageElement.textContent = message;
    }
    startSubmitting() {
        this.#containers.forEach(formContainer => {
            if (!formContainer.classList.contains('submitting')) {
                formContainer.classList.add('submitting');
            }
        });
        this.#messages.forEach((formMessage) => {
            if (formMessage.classList.contains('active')) {
                formMessage.classList.remove('active');
            }
            formMessage.textContent = null;
        });
    }
    stopSubmitting() {
        this.#containers.forEach(formContainer => {
            if (formContainer.classList.contains('submitting')) {
                formContainer.classList.remove('submitting');
            }
        });
    }
    async submit() {
        this.startSubmitting();
        try {
            await window.submitForm();
        }
        finally {
            this.stopSubmitting();
        }
    }
    validatePassword(password) {
        const minLength = 8;
        const maxLength = 36;
        const numbers = "0123456789";
        const lowerChars = "abcdefghijklmnopqrstuvwxyz";
        const upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const specialChars = "!@#$%^&*()-_=+[]{}|;:',.<>?/";
        if (password.length < minLength || password.length > maxLength) {
            return false;
        }
        let number = false;
        let lower = false;
        let upper = false;
        let special = false;
        let invalid = false;
        for (let i = 0; i < password.length; i++) {
            const currChar = password.charAt(i);
            if (numbers.includes(currChar)) {
                number = true;
            }
            else if (lowerChars.includes(currChar)) {
                lower = true;
            }
            else if (upperChars.includes(currChar)) {
                upper = true;
            }
            else if (specialChars.includes(currChar)) {
                special = true;
            }
            else {
                invalid = true;
                break;
            }
        }
        return number && lower && upper && special && !invalid;
    }
}
document.addEventListener('EnvironmentLoaded', () => {
    Object.defineProperty(window, 'Form', {
        value: new Form(),
        writable: false
    });
    window.Environment.dispatchEvent('FromLoaded');
});