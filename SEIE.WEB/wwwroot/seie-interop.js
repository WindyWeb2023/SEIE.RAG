// SEIE.WEB — JavaScript interop helpers

/**
 * Triggers a file download in the browser from a base64-encoded string.
 * @param {string} fileName - The name of the file to download.
 * @param {string} mimeType - The MIME type of the file (e.g. "application/pdf").
 * @param {string} base64Data - The base64-encoded file content.
 */
window.downloadFileFromBase64 = function (fileName, mimeType, base64Data) {
    const byteCharacters = atob(base64Data);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    const blob = new Blob([byteArray], { type: mimeType });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
};
