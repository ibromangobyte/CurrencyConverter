/**
 * Handles form submit event, performs client validation, and requests translation from API.
 * @param {Event} event 
 */
async function handleConvert(event) {
    event.preventDefault();

    const input = document.getElementById('amountInput');
    const inputError = document.getElementById('inputError');
    const submitBtn = document.getElementById('submitBtn');
    const btnText = document.getElementById('btnText');
    const btnSpinner = document.getElementById('btnSpinner');
    const resultContainer = document.getElementById('resultContainer');
    const resultBadge = document.getElementById('resultBadge');
    const resultText = document.getElementById('resultText');
    const copyBtn = document.getElementById('copyBtn');

    // Reset previous errors
    clearError();

    const rawValue = input.value.trim();

    // Client-side quick check
    if (!rawValue) {
        showError('Please enter a numerical amount.');
        return;
    }

    // Set Loading UI State
    submitBtn.disabled = true;
    btnText.textContent = 'Processing...';
    btnSpinner.hidden = false;

    try {
        const response = await fetch(`/api/convert?input=${encodeURIComponent(rawValue)}`);
        const data = await response.json();

        if (response.ok && data.success) {
            // Display Success Result
            resultContainer.hidden = false;
            resultContainer.className = 'result-card success';
            resultBadge.textContent = 'Converted Text Result';
            resultText.textContent = data.result;
            copyBtn.style.display = 'block';
        } else {
            // Show Validation Error from Backend
            const errorMsg = data.error || 'Invalid currency input.';
            showError(errorMsg);

            resultContainer.hidden = false;
            resultContainer.className = 'result-card error';
            resultBadge.textContent = 'Validation Error';
            resultText.textContent = errorMsg;
            copyBtn.style.display = 'none';
        }
    } catch (err) {
        showError('Unable to connect to server. Please try again.');
        resultContainer.hidden = false;
        resultContainer.className = 'result-card error';
        resultBadge.textContent = 'Connection Error';
        resultText.textContent = 'Failed to reach the backend service.';
        copyBtn.style.display = 'none';
    } finally {
        // Reset Button State
        submitBtn.disabled = false;
        btnText.textContent = 'Convert Amount';
        btnSpinner.hidden = true;
    }
}

/**
 * Displays field validation error messages and updates ARIA states.
 * @param {string} message 
 */
function showError(message) {
    const input = document.getElementById('amountInput');
    const inputError = document.getElementById('inputError');

    input.classList.add('is-invalid');
    input.setAttribute('aria-invalid', 'true');
    inputError.textContent = message;
    inputError.classList.add('visible');
}

/**
 * Clears field validation errors and resets ARIA states.
 */
function clearError() {
    const input = document.getElementById('amountInput');
    const inputError = document.getElementById('inputError');

    input.classList.remove('is-invalid');
    input.setAttribute('aria-invalid', 'false');
    inputError.textContent = '';
    inputError.classList.remove('visible');
}

/**
 * Copies converted string result to the user's system clipboard.
 */
async function copyToClipboard() {
    const resultText = document.getElementById('resultText').textContent;
    const copyBtn = document.getElementById('copyBtn');

    if (!resultText) return;

    try {
        await navigator.clipboard.writeText(resultText);
        copyBtn.textContent = '✓ Copied!';
        setTimeout(() => {
            copyBtn.textContent = '📋 Copy';
        }, 2000);
    } catch (err) {
        console.error('Failed to copy text: ', err);
    }
}