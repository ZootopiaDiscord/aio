// Tracks a new service worker while it downloads and applies it when the user asks.

let state = {phase: 'idle', progress: 0, version: null};
let listener = null;

// The service worker API is missing in insecure contexts and Firefox private windows
const registration = await navigator.serviceWorker?.register('service-worker.js', {updateViaCache: 'none'})
    .catch(error => console.error('Service worker registration failed', error));

// A page without a controller was loaded from the network, so it is already the newest version
if (registration && navigator.serviceWorker.controller) {
    if (registration.waiting) showReady();
    else if (registration.installing) track(registration.installing);

    registration.addEventListener('updatefound', () => track(registration.installing));
    new BroadcastChannel('update-progress').onmessage = event => {
        if (state.phase === 'downloading') setState({progress: event.data});
    };

    // iOS resumes PWAs without a navigation, which is when browsers check for updates
    document.addEventListener('visibilitychange', () => {
        if (document.visibilityState === 'visible') registration.update();
    });

    // Also reloads other open tabs, whose old cache the new worker deletes
    navigator.serviceWorker.addEventListener('controllerchange', () => location.reload());
}

function track(worker) {
    setState({phase: 'downloading', progress: 0});
    // Fetched alongside the download, so the banner doesn't wait for it afterwards
    const versionRequest = fetchVersion();
    worker.addEventListener('statechange', () => {
        if (worker.state === 'installed') showReady(versionRequest);
        // A failed download falls back to an earlier update that is still waiting
        if (worker.state === 'redundant' && !registration.installing) registration.waiting ? showReady() : setState({phase: 'idle'});
    });
}

async function showReady(versionRequest = fetchVersion()) {
    setState({phase: 'ready', version: await versionRequest});
}

function fetchVersion() {
    return fetch('version.txt', {cache: 'no-store'})
        .then(response => response.ok ? response.text() : null)
        .then(text => text?.trim() ?? null)
        .catch(() => null);
}

function setState(changes) {
    state = {...state, ...changes};
    listener?.invokeMethodAsync('OnUpdateChanged', state.phase, state.progress, state.version);
}

export function subscribe(dotNetListener) {
    listener = dotNetListener;
    setState({});
}

export function unsubscribe() {
    listener = null;
}

export function apply() {
    registration?.waiting?.postMessage('skip-waiting');
}
