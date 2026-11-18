/**
 * Pulls a readable message out of a backend error.
 * Backend errors are ErrorDto { code, message, traceId } (400 validation, 404, 409).
 */
export function extractApiErrorMessage(err: any): string | null {
  const error = err?.error;
  if (error) {
    if (typeof error === 'string') return error;
    if (error.message) return error.message;
    if (error.title) return error.title;
  }
  return null;
}
