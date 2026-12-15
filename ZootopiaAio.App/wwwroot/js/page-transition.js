// Slides the page header and content across when opening a page with a back button, and back again.

// The old page is nearly gone before the new one shows, so their translucent backgrounds never overlap
const outDuration = 120;
const inDelay = 80;
const inDuration = 200;
const shift = '2rem';
// A page that appears later than this after the old one left belongs to an unrelated navigation
const maxGap = 500;

// Copy of the old page, kept for the next page to animate
let leaving = null;

/** Copy the old page, whose header Blazor removes right after this call. */
export function leave(header) {
    leaving = {copies: [copy(header), copy(main())], backPath: backPath(header), time: performance.now()};
}

/** Slide the new page in and the copy of the old one out when going into a subpage or back out of it. */
export function enter(header) {
    const old = leaving;
    leaving = null;
    if (!old || performance.now() - old.time > maxGap || matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    // Back means arriving where the old page's back button leads, by that button or the browser
    const back = old.backPath === location.pathname;
    if (!back && !backPath(header)) return;

    // Forward: the old page leaves to the left, the new one comes from the right. Back reverses both.
    const outX = back ? shift : `-${shift}`;
    const inX = back ? `-${shift}` : shift;
    old.copies.forEach(item => slideOut(item, outX));
    slideIn(header, inX);
    slideIn(main(), inX);
}

const main = () => document.querySelector('main');

// The only link in a page header is its back button
const backPath = header => header.querySelector('a')?.pathname;

function copy(element) {
    const ghost = element.cloneNode(true);
    // Fixed descendants, like the save bar, would otherwise move with the copy
    const copies = ghost.querySelectorAll('*');
    element.querySelectorAll('*').forEach((original, i) => {
        if (getComputedStyle(original).position === 'fixed') copies[i].remove();
    });
    return {ghost, element, rect: element.getBoundingClientRect(), parent: element.parentElement};
}

function slideIn(element, x) {
    element.animate([{opacity: 0, transform: `translateX(${x})`}, {}],
        {duration: inDuration, delay: inDelay, easing: 'cubic-bezier(0.2, 0, 0, 1)', fill: 'backwards'});
}

function slideOut({ghost, element, rect, parent}, x) {
    ghost.inert = true;
    ghost.setAttribute('aria-hidden', 'true');
    Object.assign(ghost.style, {
        position: 'fixed',
        left: `${rect.left}px`,
        top: `${rect.top}px`,
        width: `${rect.width}px`,
        margin: '0',
        pointerEvents: 'none'
    });
    // Next to the original, so the copy inherits the same styles and the bars stay painted above it
    if (element.isConnected) element.after(ghost);
    else parent.append(ghost);
    ghost.animate([{}, {opacity: 0, transform: `translateX(${x})`}],
        {duration: outDuration, easing: 'cubic-bezier(0.3, 0, 1, 1)', fill: 'forwards'})
        .finished.catch(() => {}).then(() => ghost.remove());
}
