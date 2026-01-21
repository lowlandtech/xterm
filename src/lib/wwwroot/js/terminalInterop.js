/**
 * Terminal JavaScript Interop Module
 * Provides xterm.js integration for the Blazor terminal component.
 */

let terminal = null;
let fitAddon = null;
let dotNetRef = null;

/**
 * Initializes the xterm.js terminal in the specified element.
 * @param {HTMLElement} element - The container element for the terminal.
 * @param {Object} options - Terminal configuration options.
 * @param {Object} dotNetReference - Reference to the .NET object for callbacks.
 */
export async function initializeTerminal(element, options, dotNetReference) {
    if (terminal) {
        dispose();
    }

    dotNetRef = dotNetReference;

    // Import xterm.js from CDN
    const { Terminal } = await import('https://cdn.jsdelivr.net/npm/@xterm/xterm@5.5.0/+esm');
    const { FitAddon } = await import('https://cdn.jsdelivr.net/npm/@xterm/addon-fit@0.10.0/+esm');

    // Create terminal with options
    terminal = new Terminal({
        fontFamily: options.fontFamily || "Consolas, 'Courier New', monospace",
        fontSize: options.fontSize || 14,
        lineHeight: options.lineHeight || 1.2,
        cursorStyle: options.cursorStyle || 'block',
        cursorBlink: options.cursorBlink !== false,
        rows: options.rows || undefined,
        cols: options.cols || undefined,
        scrollback: options.scrollback || 1000,
        theme: options.theme || {},
        allowProposedApi: true
    });

    // Load fit addon
    fitAddon = new FitAddon();
    terminal.loadAddon(fitAddon);

    // Open terminal in the element
    terminal.open(element);

    // Fit to container
    fitAddon.fit();

    // Handle user input
    terminal.onData(async (data) => {
        if (dotNetRef) {
            try {
                await dotNetRef.invokeMethodAsync('OnTerminalInput', data);
            } catch (e) {
                console.error('Error invoking OnTerminalInput:', e);
            }
        }
    });

    // Handle resize
    const resizeObserver = new ResizeObserver(() => {
        if (fitAddon) {
            fitAddon.fit();
        }
    });
    resizeObserver.observe(element);

    // Store observer for cleanup
    terminal._resizeObserver = resizeObserver;

    // Focus the terminal
    terminal.focus();
}

/**
 * Writes data to the terminal.
 * @param {string} data - The data to write.
 */
export function write(data) {
    if (terminal) {
        terminal.write(data);
    }
}

/**
 * Writes a line to the terminal.
 * @param {string} data - The data to write.
 */
export function writeLine(data) {
    if (terminal) {
        terminal.writeln(data);
    }
}

/**
 * Clears the terminal.
 */
export function clear() {
    if (terminal) {
        terminal.clear();
    }
}

/**
 * Sets the terminal theme.
 * @param {Object} theme - The theme object.
 */
export function setTheme(theme) {
    if (terminal) {
        terminal.options.theme = theme;
    }
}

/**
 * Focuses the terminal.
 */
export function focus() {
    if (terminal) {
        terminal.focus();
    }
}

/**
 * Scrolls to the bottom of the terminal.
 */
export function scrollToBottom() {
    if (terminal) {
        terminal.scrollToBottom();
    }
}

/**
 * Fits the terminal to its container.
 */
export function fit() {
    if (fitAddon) {
        fitAddon.fit();
    }
}

/**
 * Disposes the terminal and cleans up resources.
 */
export function dispose() {
    if (terminal) {
        if (terminal._resizeObserver) {
            terminal._resizeObserver.disconnect();
            terminal._resizeObserver = null;
        }
        terminal.dispose();
        terminal = null;
    }
    fitAddon = null;
    dotNetRef = null;
}
