window.ShellUI = window.ShellUI || {};

const shortcutHandlers = new Map();

Object.assign(window.ShellUI, {
    copyToClipboard: function (text) {
        return navigator.clipboard.writeText(text);
    },

    // Whether the last click on a CopyButton copied its text.
    copied: function (button) {
        return button?._shelluiCopied ?? false;
    },

    focusElement: function (elementId) {
        const element = document.getElementById(elementId);
        if (element) element.focus();
    },

    addClassToDocument: function (className) {
        document.documentElement.classList.add(className);
    },

    removeClassFromDocument: function (className) {
        document.documentElement.classList.remove(className);
    },

    _themeObservers: new Map(),
    observeTheme: function (handle, dotNetRef) {
        this.unobserveTheme(handle);
        const root = document.documentElement;
        const observer = new MutationObserver(() => {
            dotNetRef.invokeMethodAsync("OnThemeChanged", root.classList.contains("dark")).catch(() => {});
        });
        observer.observe(root, { attributes: true, attributeFilter: ["class"] });
        this._themeObservers.set(handle, observer);
        return root.classList.contains("dark");
    },
    unobserveTheme: function (handle) {
        const observer = this._themeObservers.get(handle);
        if (observer) {
            observer.disconnect();
            this._themeObservers.delete(handle);
        }
    },

    // Enter and Space on a trigger's own element click it; a button or link inside handles its own keys. Returns whether there is one.
    initTrigger: function (element) {
        if (!element) return false;
        if (!element._shelluiTrigger) {
            element._shelluiTrigger = true;
            element.addEventListener("keydown", (e) => {
                if (e.target !== element || (e.key !== "Enter" && e.key !== " ")) return;
                e.preventDefault();
                if (!e.repeat) element.click();
            });
        }
        return !!element.querySelector('a[href], button, input, select, textarea, [tabindex]:not([tabindex="-1"])');
    },

    setupFileDrop: function (dropZoneId, inputElementId) {
        const dropZone = document.getElementById(dropZoneId);
        const input = document.getElementById(inputElementId);
        if (!dropZone || !input) return false;
        if (dropZone._shelluiDrop) dropZone.removeEventListener("drop", dropZone._shelluiDrop);
        dropZone._shelluiDrop = (e) => {
            e.preventDefault();
            e.stopPropagation();
            const files = e.dataTransfer && e.dataTransfer.files;
            if (!files || files.length === 0) return;
            const dt = new DataTransfer();
            for (let i = 0; i < files.length; i++) dt.items.add(files[i]);
            input.files = dt.files;
            input.dispatchEvent(new Event("change", { bubbles: true }));
        };
        dropZone.addEventListener("drop", dropZone._shelluiDrop);
        return true;
    },

    registerShortcut: function (handle, key, ctrl, meta, shift, alt, dotNetRef) {
        const listener = (e) => {
            if (e.key.toLowerCase() !== key.toLowerCase()) return;
            const hasModifier = (ctrl && e.ctrlKey) || (meta && e.metaKey);
            if ((ctrl || meta) ? !hasModifier : (e.ctrlKey || e.metaKey)) return;
            if (shift !== e.shiftKey) return;
            if (alt !== e.altKey) return;
            e.preventDefault();
            dotNetRef.invokeMethodAsync("OnShortcut");
        };
        window.addEventListener("keydown", listener);
        shortcutHandlers.set(handle, listener);
    },

    unregisterShortcut: function (handle) {
        const listener = shortcutHandlers.get(handle);
        if (listener) {
            window.removeEventListener("keydown", listener);
            shortcutHandlers.delete(handle);
        }
    },

    // Ref-counted so nested overlays don't unlock early.
    _scrollLockCount: 0,
    _originalOverflow: "",
    lockBodyScroll: function () {
        if (this._scrollLockCount === 0) {
            this._originalOverflow = document.body.style.overflow;
            document.body.style.overflow = "hidden";
        }
        this._scrollLockCount++;
    },
    unlockBodyScroll: function () {
        if (this._scrollLockCount === 0) return;
        this._scrollLockCount--;
        if (this._scrollLockCount === 0) {
            document.body.style.overflow = this._originalOverflow;
        }
    },

    // A stack, so a dialog opened from a dialog traps Tab inside the top one.
    _focusTraps: [],
    _focusableSelector: 'a[href], button:not([disabled]), input:not([disabled]):not([type="hidden"]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"]), [contenteditable="true"]',
    trapFocus: function (handle, element) {
        const shell = window.ShellUI;
        if (!element || shell._focusTraps.some(t => t.handle === handle)) return;
        if (shell._focusTraps.length === 0) document.addEventListener("keydown", shell._onFocusTrapKeyDown, true);
        shell._focusTraps.push({ handle: handle, element: element, previous: document.activeElement });
    },
    releaseFocus: function (handle) {
        const shell = window.ShellUI;
        const index = shell._focusTraps.findIndex(t => t.handle === handle);
        if (index < 0) return;
        const trap = shell._focusTraps.splice(index, 1)[0];
        if (shell._focusTraps.length === 0) document.removeEventListener("keydown", shell._onFocusTrapKeyDown, true);
        if (trap.previous && trap.previous.isConnected && typeof trap.previous.focus === "function") trap.previous.focus();
    },
    _onFocusTrapKeyDown: function (e) {
        if (e.key !== "Tab") return;
        const shell = window.ShellUI;
        const trap = shell._focusTraps[shell._focusTraps.length - 1];
        if (!trap || !trap.element.isConnected) return;
        const root = trap.element;
        const items = Array.from(root.querySelectorAll(shell._focusableSelector)).filter(el => el.getClientRects().length > 0);
        const active = document.activeElement;
        if (items.length === 0) {
            e.preventDefault();
            root.focus();
            return;
        }
        const first = items[0];
        const last = items[items.length - 1];
        if (!root.contains(active)) {
            e.preventDefault();
            (e.shiftKey ? last : first).focus();
        } else if (e.shiftKey && (active === first || active === root)) {
            e.preventDefault();
            last.focus();
        } else if (!e.shiftKey && active === last) {
            e.preventDefault();
            first.focus();
        }
    },

    // Bubble phase: scrolling inside the dropdown doesn't fire, only page scroll does.
    _dismissHandlers: new Map(),
    onDismissEvents: function (handle, dotNetRef) {
        const listener = () => dotNetRef.invokeMethodAsync("OnDismissEvent");
        window.addEventListener("scroll", listener);
        window.addEventListener("resize", listener);
        this._dismissHandlers.set(handle, listener);
    },
    offDismissEvents: function (handle) {
        const listener = this._dismissHandlers.get(handle);
        if (listener) {
            window.removeEventListener("scroll", listener);
            window.removeEventListener("resize", listener);
            this._dismissHandlers.delete(handle);
        }
    },

    // Here rather than in shellui-sidebar.js: a dynamic import 404s once compiled into a consumer's RCL.
    _sidebarHandlers: new Map(),
    initSidebar: function (handle, dotNetRef, element) {
        this.disposeSidebar(handle);
        // Blazor toggles this one, so the static-page code below leaves it alone.
        if (element) element._shelluiInteractive = true;

        const media = window.matchMedia("(max-width: 767px)");
        const notify = (isMobile) => {
            dotNetRef.invokeMethodAsync("OnMobileChanged", isMobile).catch(() => {});
        };
        const handleChange = () => notify(media.matches);
        const handleKeydown = (e) => {
            if ((e.key === "b" || e.key === "B") && (e.metaKey || e.ctrlKey)) {
                e.preventDefault();
                dotNetRef.invokeMethodAsync("OnToggle").catch(() => {});
            }
        };

        notify(media.matches);
        media.addEventListener("change", handleChange);
        document.addEventListener("keydown", handleKeydown);
        this._sidebarHandlers.set(handle, { media, handleChange, handleKeydown });
    },
    disposeSidebar: function (handle) {
        const h = this._sidebarHandlers.get(handle);
        if (!h) return;
        h.media.removeEventListener("change", h.handleChange);
        document.removeEventListener("keydown", h.handleKeydown);
        this._sidebarHandlers.delete(handle);
    },

    // The browser moves the panels during a drag or key press and reports the sizes once, so it never waits on the server.
    _resizeHandles: new Map(),
    initResizeHandle: function (handle, element, dotNetRef) {
        const shell = window.ShellUI;
        shell.disposeResizeHandle(handle);
        if (!element) return;
        const context = () => {
            const group = element.parentElement;
            if (!group || element.dataset.disabled === "true") return null;
            const panels = Array.from(group.children).filter(c => c.hasAttribute("data-panel"));
            const index = Array.from(group.children).filter(c => c.hasAttribute("data-handle")).indexOf(element);
            const before = panels[index], after = panels[index + 1];
            if (!before || !after) return null;
            const read = (panel, key, fallback) => { const v = parseFloat(panel.dataset[key]); return isNaN(v) ? fallback : v; };
            const sizes = panels.map(p => read(p, "size", 0));
            const pair = sizes[index] + sizes[index + 1];
            return {
                vertical: group.dataset.direction === "vertical",
                panels, index, before, after, sizes, pair,
                min: Math.max(read(before, "minSize", 0), pair - read(after, "maxSize", 100)),
                max: Math.min(read(before, "maxSize", 100), pair - read(after, "minSize", 0))
            };
        };
        const apply = (ctx, size) => {
            size = Math.min(ctx.max, Math.max(ctx.min, size));
            ctx.sizes[ctx.index] = size;
            ctx.sizes[ctx.index + 1] = ctx.pair - size;
            ctx.before.style.flexGrow = ctx.sizes[ctx.index];
            ctx.after.style.flexGrow = ctx.sizes[ctx.index + 1];
            element.setAttribute("aria-valuenow", Math.round(size));
        };
        const commit = (ctx) => dotNetRef.invokeMethodAsync("OnLayoutChanged", ctx.sizes).catch(() => {});
        const onPointerDown = (e) => {
            if (e.button !== 0) return;
            const ctx = context();
            if (!ctx) return;
            const total = ctx.panels.reduce((sum, p) => sum + (ctx.vertical ? p.offsetHeight : p.offsetWidth), 0);
            if (!total) return;
            e.preventDefault();
            const start = ctx.vertical ? e.clientY : e.clientX;
            const startSize = ctx.sizes[ctx.index];
            element.setPointerCapture(e.pointerId);
            element.dataset.dragging = "true";
            document.body.style.cursor = ctx.vertical ? "row-resize" : "col-resize";
            document.body.style.userSelect = "none";
            const onMove = (m) => apply(ctx, startSize + ((ctx.vertical ? m.clientY : m.clientX) - start) / total * 100);
            const onUp = () => {
                element.removeEventListener("pointermove", onMove);
                element.removeEventListener("pointerup", onUp);
                element.removeEventListener("pointercancel", onUp);
                delete element.dataset.dragging;
                document.body.style.cursor = "";
                document.body.style.userSelect = "";
                commit(ctx);
            };
            element.addEventListener("pointermove", onMove);
            element.addEventListener("pointerup", onUp);
            element.addEventListener("pointercancel", onUp);
        };
        const onKeyDown = (e) => {
            const ctx = context();
            if (!ctx) return;
            const step = parseFloat(element.dataset.step) || 10;
            const back = ctx.vertical ? "ArrowUp" : "ArrowLeft";
            const forward = ctx.vertical ? "ArrowDown" : "ArrowRight";
            const current = ctx.sizes[ctx.index];
            let size;
            if (e.key === back) size = current - step;
            else if (e.key === forward) size = current + step;
            else if (e.key === "Home") size = ctx.min;
            else if (e.key === "End") size = ctx.max;
            else return;
            e.preventDefault();
            apply(ctx, size);
            commit(ctx);
        };
        element.addEventListener("pointerdown", onPointerDown);
        element.addEventListener("keydown", onKeyDown);
        shell._resizeHandles.set(handle, { element, onPointerDown, onKeyDown });
    },
    disposeResizeHandle: function (handle) {
        const shell = window.ShellUI;
        const h = shell._resizeHandles.get(handle);
        if (!h) return;
        h.element.removeEventListener("pointerdown", h.onPointerDown);
        h.element.removeEventListener("keydown", h.onKeyDown);
        shell._resizeHandles.delete(handle);
    },

    // Dragging the panel or the overlay towards the drawer's edge moves the drawer; letting go closes it or puts it back.
    // It closes with a click on the overlay, so nothing waits on the server during the drag, and the listeners go with the elements.
    initDrawerDrag: function (panel, overlay, side) {
        if (!panel || !overlay || panel._shelluiDrag) return;
        panel._shelluiDrag = true;
        const vertical = side === "Top" || side === "Bottom";
        const towardsEdge = side === "Bottom" || side === "Right" ? 1 : -1;
        const closeAtShare = 0.25;
        const swipeSpeed = 0.4; // px per ms
        const swipeDistance = 30;
        const duration = 300;
        const noDrag = 'input, textarea, select, [contenteditable="true"], [role="slider"], [role="separator"], [data-shellui-no-drag]';
        let drag = null;
        let closing = false;

        const size = () => vertical ? panel.offsetHeight : panel.offsetWidth;
        const move = (offset, transition) => {
            panel.style.transition = transition ? `transform ${duration}ms cubic-bezier(0.32, 0.72, 0, 1)` : "none";
            overlay.style.transition = transition ? `opacity ${duration}ms` : "none";
            panel.style.transform = offset ? `translate${vertical ? "Y" : "X"}(${offset * towardsEdge}px)` : "";
            overlay.style.opacity = offset ? 1 - offset / size() : "";
        };
        // Whether something under the pointer can still scroll the way the drag goes.
        const scrolls = (target) => {
            for (let el = target; ; el = el.parentElement) {
                const style = getComputedStyle(el);
                if (/auto|scroll/.test(vertical ? style.overflowY : style.overflowX)) {
                    const before = Math.abs(vertical ? el.scrollTop : el.scrollLeft);
                    const after = vertical ? el.scrollHeight - el.clientHeight - before : el.scrollWidth - el.clientWidth - before;
                    if ((towardsEdge > 0 ? before : after) > 1) return true;
                }
                if (el === panel) return false;
            }
        };
        const measure = (point) => {
            const x = point.clientX - drag.x;
            const y = point.clientY - drag.y;
            drag.offset = (vertical ? y : x) * towardsEdge;
            return drag.offset > Math.abs(vertical ? x : y);
        };
        const onMove = (e) => {
            if (e.pointerId !== drag?.id) return;
            // A press on a scrollbar can end without a pointerup.
            if (e.buttons === 0) return onEnd(e);
            const towards = measure(e);
            if (!drag.active) {
                if (!towards || drag.offset < drag.threshold) return;
                drag.active = true;
                drag.source.setPointerCapture(e.pointerId);
                window.getSelection()?.removeAllRanges();
                panel.style.userSelect = "none";
            }
            move(Math.max(0, drag.offset), false);
        };
        const onEnd = (e) => {
            if (e.pointerId !== drag?.id) return;
            window.removeEventListener("pointermove", onMove);
            window.removeEventListener("pointerup", onEnd);
            window.removeEventListener("pointercancel", onEnd);
            const { active, offset, time } = drag;
            drag = null;
            if (!active) return;
            panel.style.userSelect = "";

            // The browser clicks whatever the drag ended on.
            const stopClick = (click) => { click.preventDefault(); click.stopImmediatePropagation(); };
            window.addEventListener("click", stopClick, true);
            setTimeout(() => window.removeEventListener("click", stopClick, true));

            const swiped = offset > swipeDistance && offset / (e.timeStamp - time) > swipeSpeed;
            closing = e.type === "pointerup" && (swiped || offset > size() * closeAtShare);
            move(closing ? size() : 0, true);
            if (!closing) {
                // Pressing the overlay took the focus, and Escape needs it in the panel.
                if (!panel.contains(document.activeElement)) panel.focus({ preventScroll: true });
                return;
            }
            setTimeout(() => {
                overlay.click();
                // The app can keep the drawer open.
                setTimeout(() => { closing = false; if (panel.isConnected) move(0, true); }, 1000);
            }, duration);
        };
        const onDown = (e) => {
            if (drag || closing || !e.isPrimary || e.button !== 0) return;
            if (e.currentTarget === panel && (e.target.closest(noDrag) || e.target.closest('[role="dialog"], [role="alertdialog"]') !== panel || scrolls(e.target))) return;
            drag = { id: e.pointerId, source: e.currentTarget, x: e.clientX, y: e.clientY, time: e.timeStamp, offset: 0, threshold: e.pointerType === "mouse" ? 4 : 10, active: false };
            window.addEventListener("pointermove", onMove);
            window.addEventListener("pointerup", onEnd);
            window.addEventListener("pointercancel", onEnd);
        };
        // Otherwise the browser takes a touch for scrolling and cancels the pointer.
        const onTouchMove = (e) => {
            if (drag && e.cancelable && (drag.active || measure(e.touches[0]))) e.preventDefault();
        };
        for (const element of [panel, overlay]) {
            element.addEventListener("pointerdown", onDown);
            element.addEventListener("touchmove", onTouchMove, { passive: false });
        }
    }
});

// No component uses these; they stay for apps that call them.
Object.assign(window.ShellUI, {
    focusBody: function () { document.body.focus(); },
    toggleClassOnDocument: function (className) { document.documentElement.classList.toggle(className); },
    openUrl: function (url, target) { window.open(url, target || "_blank"); },
    assignFilesToInput: function (input, dataTransfer) {
        if (!input || !dataTransfer || !dataTransfer.files) return false;
        input.files = dataTransfer.files;
        input.dispatchEvent(new Event("change", { bubbles: true }));
        return true;
    }
});

// Enhanced navigation copies the server's <html> attributes over the page's, which drops the dark class; put the stored theme back.
if (!window.ShellUI._themeOnNavigation) {
    window.ShellUI._themeOnNavigation = true;
    const applyStoredTheme = () => {
        const theme = localStorage.getItem("theme");
        if (theme) document.documentElement.classList.toggle("dark", theme === "dark");
    };
    // blazor.web.js loads after this file, so Blazor exists only once the page has parsed.
    const listen = () => window.Blazor?.addEventListener?.("enhancedload", applyStoredTheme);
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", listen);
    else listen();
}

// Menus, popovers, pickers and tooltips: one that would stick out of the left or right of the window moves back in.
// It runs when the panel is added, before it is painted, so the panel doesn't jump.
if (!window.ShellUI._keepInView) {
    window.ShellUI._keepInView = true;
    const selector = "[data-keep-in-view]";
    const gap = 8;
    const place = (panel) => {
        panel.style.translate = "";
        const parent = panel.offsetParent;
        if (!parent) return;
        const translate = getComputedStyle(panel).translate;
        const [x, y = "0px"] = !translate || translate === "none" ? ["0px"] : translate.split(" ");
        const width = panel.offsetWidth;
        // offsetLeft leaves out the opening animation, which getBoundingClientRect would include.
        const left = parent.getBoundingClientRect().left + parent.clientLeft + panel.offsetLeft
            + (x.endsWith("%") ? width * parseFloat(x) / 100 : parseFloat(x));
        const windowWidth = document.documentElement.clientWidth;
        let shift = left + width > windowWidth ? windowWidth - gap - left - width : 0;
        if (left + shift < 0) shift = gap - left;
        if (shift) panel.style.translate = `calc(${x} + ${shift}px) ${y}`;
    };
    new MutationObserver((changes) => {
        for (const { addedNodes } of changes) {
            for (const node of addedNodes) {
                if (node.nodeType !== Node.ELEMENT_NODE) continue;
                if (node.matches(selector)) place(node);
                node.querySelectorAll(selector).forEach(place);
            }
        }
    }).observe(document.documentElement, { childList: true, subtree: true });
    window.addEventListener("resize", () => document.querySelectorAll(selector).forEach(place));
}

// Motion components start once they scroll into view. data-visible marks the ones that have.
if (!window.ShellUI._motion) {
    window.ShellUI._motion = true;
    const selector = "[data-shellui-motion]";

    // Reveal is a CSS transition. A negative delay starts it partway through.
    const reveal = (element, elapsed) => {
        const { style } = element;
        const own = style.transitionDelay;
        if (elapsed) style.transitionDelay = `${parseFloat(getComputedStyle(element).transitionDelay) * 1000 - elapsed}ms`;
        getComputedStyle(element).opacity;
        element.setAttribute("data-visible", "");
        getComputedStyle(element).opacity;
        style.transitionDelay = own;
    };

    // NumberTicker: the first child is the finished text, the second counts up to it.
    const counted = new WeakMap();
    const count = (element, elapsed, from = Number(element.dataset.from)) => {
        element.setAttribute("data-visible", "");
        cancelAnimationFrame(counted.get(element)?.frame);
        const [finished, text] = [...element.children].map(child => child.firstChild);
        const { value, decimals, duration, delay, culture } = element.dataset;
        const numbers = new Intl.NumberFormat(culture || "en-US", { minimumFractionDigits: decimals, maximumFractionDigits: decimals });
        const still = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        const start = performance.now() - elapsed + Number(delay);
        const step = () => {
            const progress = still ? 1 : Math.min(1, Math.max(0, (performance.now() - start) / duration));
            const shown = from + (value - from) * (1 - (1 - progress) ** 4);
            text.data = progress < 1 ? numbers.format(shown) : finished.data;
            counted.set(element, { value, shown, frame: progress < 1 ? requestAnimationFrame(step) : 0 });
        };
        step();
    };

    const starts = { reveal, count };
    const shown = new WeakMap();
    const show = (element, time = performance.now()) => {
        shown.set(element, { path: location.pathname, time });
        starts[element.dataset.shelluiMotion](element, performance.now() - time);
    };
    const observer = new IntersectionObserver((entries) => {
        for (const { target, isIntersecting } of entries) {
            if (!isIntersecting) continue;
            observer.unobserve(target);
            show(target);
        }
    });
    const watch = (element) => {
        observer.unobserve(element);
        observer.observe(element);
    };
    const shownHere = (element) => shown.get(element)?.path === location.pathname;
    const startOver = (element) => {
        element.style.transitionProperty = "none";
        getComputedStyle(element).opacity;
        element.style.transitionProperty = "";
        counted.delete(element);
        watch(element);
    };
    const find = (nodes) => [...nodes].filter(node => node.nodeType === Node.ELEMENT_NODE)
        .flatMap(node => [...(node.matches(selector) ? [node] : []), ...node.querySelectorAll(selector)]);
    new MutationObserver((changes) => {
        // Sets, because an element can be reported again with each part of it that was added.
        const gone = new Set(), arrived = new Set(), changed = new Set();
        for (const { type, target, addedNodes, removedNodes } of changes) {
            if (type === "childList") {
                find(removedNodes).forEach(element => gone.add(element));
                find(addedNodes).forEach(element => arrived.add(element));
            } else if (target.matches(selector)) changed.add(target);
        }
        for (const element of changed) {
            if (!shown.has(element)) continue;
            // Enhanced navigation drops attributes the server didn't send. The same page stays as it was; a new one starts over.
            if (!element.hasAttribute("data-visible")) {
                if (!shownHere(element)) {
                    startOver(element);
                    continue;
                }
                element.setAttribute("data-visible", "");
            }
            if (counted.has(element) && element.dataset.value !== counted.get(element).value) count(element, 0, counted.get(element).shown);
        }
        if (!arrived.size) return;
        // Blazor swaps prerendered elements for new ones when it starts. The new one carries on where the old one was.
        const removed = [...gone];
        const added = [...document.querySelectorAll(selector)].filter(element => arrived.has(element));
        const swapped = removed.length === added.length;
        added.forEach((element, i) => {
            if (swapped && shownHere(removed[i])) show(element, shown.get(removed[i]).time);
            else watch(element);
        });
    }).observe(document.documentElement, { childList: true, subtree: true, attributeFilter: ["data-visible", "data-value"] });
    document.querySelectorAll(selector).forEach(watch);

    // Marquee repeats its content. Only the first copy takes part in the Tab order; the others can still be clicked.
    document.addEventListener("keydown", (e) => {
        if (e.key !== "Tab") return;
        document.querySelectorAll("[data-marquee-copy] :is(a, button, input, select, textarea, [tabindex])").forEach(element => { element.tabIndex = -1; });
    }, true);
}

// MaskedInput: formats the text before Blazor sees the event, and keeps the caret next to the same character.
// The component formats the same way in C#; keep the two in step.
if (!window.ShellUI._maskedInputs) {
    window.ShellUI._maskedInputs = true;
    const slots = { "#": /[0-9]/, "a": /\p{L}/u, "*": /[\p{L}0-9]/u };
    const parse = (mask) => [...mask.matchAll(/\\(.)|(.)/gs)].map(([, escaped, char]) =>
        escaped === undefined && slots[char] ? { slot: slots[char] } : { literal: escaped ?? char });
    const format = (tokens, text, closing) => {
        let result = "", literals = "", matched = 0, next = 0;
        for (const { slot, literal } of tokens) {
            if (!slot) {
                if (matched === literals.length && text[next] === literal) { matched++; next++; }
                literals += literal;
                continue;
            }
            while (next < text.length && !slot.test(text[next])) next++;
            if (next === text.length) return result + literals.slice(0, matched);
            result += literals + text[next++];
            literals = "";
            matched = 0;
        }
        return result + (closing ? literals : literals.slice(0, matched));
    };
    document.addEventListener("input", (e) => {
        const input = e.target;
        const mask = input.dataset?.shelluiMask;
        if (!mask || e.isComposing) return;
        const tokens = parse(mask);
        const formatted = format(tokens, input.value, true);
        if (formatted === input.value) return;
        let caret = format(tokens, input.value.slice(0, input.selectionStart), false).length;
        // Delete on a separator steps over it, or it would come back each time.
        if (e.inputType === "deleteContentForward") while (tokens[caret]?.literal) caret++;
        input.value = formatted;
        input.setSelectionRange(caret, caret);
    }, true);
}

// Components that work without interactivity: static pages, and interactive ones before Blazor has started.
if (!window.ShellUI._staticPages) {
    window.ShellUI._staticPages = true;

    const toggleTheme = () => {
        const dark = document.documentElement.classList.toggle("dark");
        localStorage.setItem("theme", dark ? "dark" : "light");
    };

    const copy = (button) => {
        const done = () => {
            if (button.dataset.copied === undefined) button._shelluiTitle = button.title;
            button.dataset.copied = "";
            button.title = "Copied!";
            clearTimeout(button._shelluiTimer);
            button._shelluiTimer = setTimeout(() => {
                delete button.dataset.copied;
                button.title = button._shelluiTitle;
            }, 2000);
            return true;
        };
        // No clipboard on pages served over plain http.
        button._shelluiCopied = navigator.clipboard?.writeText(button.dataset.shelluiCopy).then(done, () => false) ?? false;
    };

    // Sidebars Blazor isn't running. The server doesn't know they were toggled, so a cookie keeps the state for DefaultOpen.
    const toggleSidebar = (provider) => {
        if (!provider || provider._shelluiInteractive) return false;
        const mobile = window.matchMedia("(max-width: 767px)").matches;
        for (const sidebar of provider.querySelectorAll("[data-collapsible-mode]")) {
            const collapsed = sidebar.dataset.state === "collapsed";
            if (mobile) sidebar.toggleAttribute("data-mobile-open");
            if (mobile && !collapsed) continue;
            sidebar.dataset.state = collapsed ? "expanded" : "collapsed";
            sidebar.dataset.collapsible = collapsed ? "" : sidebar.dataset.collapsibleMode;
            for (const part of sidebar.querySelectorAll("[data-toggled-style]")) {
                const style = part.getAttribute("style");
                part.setAttribute("style", part.dataset.toggledStyle);
                part.dataset.toggledStyle = style;
            }
            if (!mobile) document.cookie = `sidebar_state=${collapsed}; path=/; max-age=604800; samesite=lax`;
        }
        return true;
    };

    const togglePassword = (button) => {
        const input = button.closest("[data-shellui-password]")?.querySelector("input");
        if (!input) return;
        const show = input.type === "password";
        input.type = show ? "text" : "password";
        button.setAttribute("aria-pressed", show);
    };

    document.addEventListener("click", (e) => {
        const target = e.target.closest?.("[data-shellui-theme-toggle], [data-shellui-copy], [data-shellui-password-toggle], [data-sidebar=trigger], [data-sidebar=rail], [data-sidebar=backdrop]");
        if (!target || target.disabled) return;
        if (target.dataset.shelluiThemeToggle !== undefined) toggleTheme();
        else if (target.dataset.shelluiCopy !== undefined) copy(target);
        else if (target.dataset.shelluiPasswordToggle !== undefined) togglePassword(target);
        else toggleSidebar(target.closest("[data-shellui-sidebar]"));
    }, true);

    // Browsers save a password, and keep other text for autocomplete, by the type the input has when the form is sent.
    document.addEventListener("submit", (e) => {
        e.target.querySelectorAll("[data-shellui-password-toggle][aria-pressed=true]").forEach(togglePassword);
    }, true);

    document.addEventListener("keydown", (e) => {
        if (e.key.toLowerCase() === "b" && (e.metaKey || e.ctrlKey)) {
            if (toggleSidebar(document.querySelector("[data-shellui-sidebar]"))) e.preventDefault();
        } else if (e.key === "Escape") {
            document.querySelectorAll("[data-mobile-open]").forEach(s => s.removeAttribute("data-mobile-open"));
        }
    });

    // InputOTP: one input lies over the boxes. The digit at the caret is kept selected, so typing replaces it.
    const codeBoxes = (input) => input?.closest?.("[data-shellui-otp]");
    const showCode = (input) => {
        const active = document.activeElement === input;
        const { value, selectionStart: start, selectionEnd: end } = input;
        codeBoxes(input).querySelectorAll("[data-otp-slot]").forEach((slot, i) => {
            if (slot.dataset.char !== value[i]) {
                if (i < value.length) slot.dataset.char = value[i];
                else delete slot.dataset.char;
            }
            slot.toggleAttribute("data-active", active && (start === end ? i === start : i >= start && i < end));
        });
    };
    const selectDigit = (input, index) => {
        const last = codeBoxes(input).dataset.shelluiOtp - 1;
        index = Math.max(0, Math.min(index, input.value.length, last));
        input.setSelectionRange(index, index + 1);
        showCode(input);
    };

    // Capture phase: the code is cleaned up before Blazor reads it.
    document.addEventListener("input", (e) => {
        const boxes = codeBoxes(e.target);
        if (!boxes) return;
        const input = e.target;
        const digits = (text) => text.replace(/[^0-9]/g, "").slice(0, boxes.dataset.shelluiOtp);
        let caret = digits(input.value.slice(0, input.selectionStart)).length;
        if (input.value !== digits(input.value)) input.value = digits(input.value);
        // Backspace inside the code goes on to the digit before.
        if (e.inputType === "deleteContentBackward" && caret < input.value.length) caret--;
        selectDigit(input, caret);
    }, true);
    document.addEventListener("keydown", (e) => {
        if (!codeBoxes(e.target) || e.shiftKey || e.ctrlKey || e.metaKey || e.altKey) return;
        const input = e.target;
        const index = { ArrowLeft: input.selectionStart - 1, ArrowRight: input.selectionStart + 1, Home: 0, End: input.value.length }[e.key];
        if (index === undefined) return;
        e.preventDefault();
        selectDigit(input, index);
    });
    document.addEventListener("click", (e) => {
        const boxes = codeBoxes(e.target);
        if (!boxes || e.target.tagName !== "INPUT") return;
        const slots = [...boxes.querySelectorAll("[data-otp-slot]")];
        const index = slots.findIndex(slot => e.clientX <= slot.getBoundingClientRect().right);
        selectDigit(e.target, index < 0 ? slots.length : index);
    });
    // Blazor changes the boxes too, for example when the app clears a wrong code.
    const boxObserver = new MutationObserver(() => { if (codeBoxes(document.activeElement)) showCode(document.activeElement); });
    document.addEventListener("focusin", (e) => {
        const boxes = codeBoxes(e.target);
        if (!boxes) return;
        selectDigit(e.target, e.target.value.length);
        boxObserver.observe(boxes, { subtree: true, attributeFilter: ["data-char"] });
    });
    document.addEventListener("focusout", (e) => {
        if (!codeBoxes(e.target)) return;
        boxObserver.disconnect();
        showCode(e.target);
    });
    document.addEventListener("selectionchange", () => { if (codeBoxes(document.activeElement)) showCode(document.activeElement); });
}

// ES module re-exports so consumers who import this file dynamically still work. The CLI installs the file without them.
export function copyToClipboard(text) { return window.ShellUI.copyToClipboard(text); }
export function focusElement(elementId) { return window.ShellUI.focusElement(elementId); }
export function addClassToDocument(className) { return window.ShellUI.addClassToDocument(className); }
export function removeClassFromDocument(className) { return window.ShellUI.removeClassFromDocument(className); }
export function observeTheme(handle, dotNetRef) { return window.ShellUI.observeTheme(handle, dotNetRef); }
export function unobserveTheme(handle) { return window.ShellUI.unobserveTheme(handle); }
export function initTrigger(element) { return window.ShellUI.initTrigger(element); }
export function setupFileDrop(dropZoneId, inputElementId) { return window.ShellUI.setupFileDrop(dropZoneId, inputElementId); }
export function registerShortcut(handle, key, ctrl, meta, shift, alt, dotNetRef) {
    return window.ShellUI.registerShortcut(handle, key, ctrl, meta, shift, alt, dotNetRef);
}
export function unregisterShortcut(handle) { return window.ShellUI.unregisterShortcut(handle); }
export function lockBodyScroll() { return window.ShellUI.lockBodyScroll(); }
export function unlockBodyScroll() { return window.ShellUI.unlockBodyScroll(); }
export function trapFocus(handle, element) { return window.ShellUI.trapFocus(handle, element); }
export function releaseFocus(handle) { return window.ShellUI.releaseFocus(handle); }
export function onDismissEvents(handle, dotNetRef) { return window.ShellUI.onDismissEvents(handle, dotNetRef); }
export function offDismissEvents(handle) { return window.ShellUI.offDismissEvents(handle); }
export function initResizeHandle(handle, element, dotNetRef) { return window.ShellUI.initResizeHandle(handle, element, dotNetRef); }
export function disposeResizeHandle(handle) { return window.ShellUI.disposeResizeHandle(handle); }
