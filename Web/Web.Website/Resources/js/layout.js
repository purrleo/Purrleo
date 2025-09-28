class Layout {
    #viewDocker = document.getElementById('viewDocker');
    #viewScripts = [];
    #viewPickers = [];
    curScrollHeight;
    constructor() {
        const url = new URL(window.location.href);
        const params = new URLSearchParams(url.search);
        const selectedView = params.get('view');
        if (selectedView === null) {
            this.navigateLayoutView('about-me');
        }
        else {
            this.navigateLayoutView(selectedView);
        }
        window.addEventListener('resize', this.handleWindowResized);
    }
    addViewPicker(viewPicker) {
        if (!this.#viewPickers.contains(viewPicker)) {
            this.#viewPickers.add(viewPicker);
        }
    }
    handleLayoutScrolled(event) {
        const scrollHeight = window.scrollY;
        const headerBar = document.getElementById('navigationBar');
        if (this.curScrollHeight != null) {
            if (scrollHeight < this.curScrollHeight - window.innerHeight * 0.2) {
                headerBar.classList.remove('hidden');
                this.curScrollHeight = scrollHeight;
            }
            else if (scrollHeight > this.curScrollHeight + window.innerHeight * 0.25) {
                headerBar.classList.add('hidden');
                this.curScrollHeight = scrollHeight;
            }
        }
        else {
            this.curScrollHeight = scrollHeight;
        }
    }
    handleWindowResized() {
        this.curScrollHeight = window.scrollY;
        const headerBar = document.getElementById('navigationBar');
        headerBar.classList.remove('hidden');
    }
    async navigateLayoutView(layoutView, redirect = null) {
        if (!window.Environment.startFetching()) {
            return;
        }
        let result;
        try {
            let requestLink;
            if (redirect != null) {
                requestLink = `${window.Environment.Domain}/get-layout-view?view=${layoutView}&redirect=${redirect}&version=${window.Environment.Version}`;
            }
            else {
                requestLink = `${window.Environment.Domain}/get-layout-view?view=${layoutView}&version=${window.Environment.Version}`;
            }
            const response = await fetch(requestLink);
            if (!response.ok) {
                const errorBody = await response.text();
                console.error(`Failed to fetch layout: ${response.status} ${response.statusText}`);
                document.open();
                document.write(errorBody);
                document.close();
                return;
            }
            result = await response.text();
        }
        catch (error) {
            console.error(`Failure fetching view: ${error}`);
        }
        finally {
            window.Environment.stopFetching();
        }
        window.Environment.dispatchEvent('viewLoading');
        this.removeViewElements();
        window.View = {};
        const viewData = document.createElement('div');
        viewData.innerHTML = result;
        this.#viewDocker.innerHTML = viewData.querySelector('#view').innerHTML;
        const fetchedScripts = viewData.querySelectorAll('script');
        fetchedScripts.forEach(fetchedScript => {
            const insertedScript = document.createElement('script');
            [...fetchedScript.attributes].forEach(attr => {
                insertedScript.setAttribute(attr.name, attr.value);
            });
            if (!fetchedScript.src) {
                insertedScript.textContent = fetchedScript.textContent;
            }
            document.body.appendChild(insertedScript);
            this.#viewScripts.push(insertedScript);
        });
        const params = new URLSearchParams(window.location.search);
        params.set('view', layoutView);
        window.history.replaceState({}, '', `${window.location.pathname}?${params.toString()}`);
        window.Environment.initializeFadeInObserver();
        window.Environment.dispatchEvent('viewLoaded');
        if (window.scrollY > 250) {
            window.scrollTo(0, 250);
            requestAnimationFrame(() => {
                window.scrollTo({
                    top: 0,
                    behavior: 'smooth'
                });
            });
        } else {
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
        }
    }
    async profileButtonClicked() {
        if (!window.Environment.startFetching()) {
            return;
        }
        let sessionValid;
        try {
            let response = await fetch(`${window.Environment.Domain}/check-web-session`, { method: 'GET' });
            if (response.ok) {
                let result = await response.json();
                sessionValid = result.STATE === "OK";
            }
            else {
                sessionValid = false;
            }
        }
        catch (error) {
            console.log(error);
            sessionValid = false;
        }
        finally {
            window.Environment.stopFetching();
        }
        if (sessionValid) {
            await this.navigateLayoutView('my-profile');
        }
        else {
            window.Environment.navigateForm('login', '?view=my-profile');
        }
    }
    removeViewElements() {
        this.#viewScripts.forEach(viewScript => {
            if (viewScript.parentNode) {
                viewScript.parentNode.removeChild(viewScript);
            }
        });
        this.viewScripts = [];
        window.Environment.removePickers(this.#viewPickers);
    }
}
document.addEventListener('EnvironmentLoaded', () => {
    Object.defineProperty(window, 'Layout', {
        value: new Layout(),
        writable: false
    });
    window.Environment.dispatchEvent('LayoutLoaded');
});