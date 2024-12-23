/**
 * Checks if a given string is not empty.
 *
 * This function returns `true` if the provided string is not `null`, `undefined`, or an empty string (`''`).
 *
 * @param value - The value to check.
 * @returns `true` if the string is not empty, otherwise `false`.
 */
export function isNotEmpty(value: unknown): boolean {
    return value !== null && value !== undefined && value !== '';
  }