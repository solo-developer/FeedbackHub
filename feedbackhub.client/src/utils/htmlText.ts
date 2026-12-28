/** Whether two formatted texts say the same. Spaces don't count, as the editor changes those when it tidies the HTML. */
export const hasSameText = (a: string, b: string) => letters(a) === letters(b);

const letters = (html: string) => (new DOMParser().parseFromString(html, 'text/html').body.textContent ?? '').replace(/\s+/g, '');
