/**
 * Lightweight date helpers (replaces moment.js to reduce bundle size).
 */

const MS_SEC = 1000;
const MS_MIN = 60 * MS_SEC;
const MS_HOUR = 60 * MS_MIN;
const MS_DAY = 24 * MS_HOUR;
const MS_MONTH = 30 * MS_DAY;
const MS_YEAR = 365 * MS_DAY;

function toDate(value: string | Date): Date {
  return typeof value === 'string' ? new Date(value) : value;
}

/** Format relative time: "just now", "5m", "3h", "2d", "4mo", "1y" */
export function formatRelativeTime(date: string | Date): string {
  const now = Date.now();
  const input = toDate(date).getTime();
  const diff = now - input;

  if (diff < MS_MIN) return 'just now';
  if (diff < MS_HOUR) return `${Math.floor(diff / MS_MIN)}m`;
  if (diff < MS_DAY) return `${Math.floor(diff / MS_HOUR)}h`;
  if (diff < MS_MONTH) return `${Math.floor(diff / MS_DAY)}d`;
  if (diff < MS_YEAR) return `${Math.floor(diff / MS_MONTH)}mo`;
  return `${Math.floor(diff / MS_YEAR)}y`;
}

/** YYYY-MM-DD for grouping keys */
export function toYYYYMMDD(d: Date): string {
  const y = d.getFullYear();
  const m = String(d.getMonth() + 1).padStart(2, '0');
  const day = String(d.getDate()).padStart(2, '0');
  return `${y}-${m}-${day}`;
}

export function startOfDay(d: Date): Date {
  const out = new Date(d);
  out.setHours(0, 0, 0, 0);
  return out;
}

export function isSameDay(a: Date, b: Date): boolean {
  return (
    a.getFullYear() === b.getFullYear() &&
    a.getMonth() === b.getMonth() &&
    a.getDate() === b.getDate()
  );
}

/** "DD MMM YYYY" e.g. 04 Feb 2025 */
export function formatDDMMMYYYY(d: Date): string {
  return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
}

/** Get date key for a message (start of day in YYYY-MM-DD) */
export function getMessageDateKey(createdAt: string | Date): string {
  return toYYYYMMDD(startOfDay(toDate(createdAt)));
}

/**
 * Get display label for a date key (YYYY-MM-DD).
 * Pass today and yesterday Date objects (start of day) for "Today" / "Yesterday".
 */
export function getMessageDateLabel(
  dateKey: string,
  today: Date,
  yesterday: Date,
  options: { todayLabel: string; yesterdayLabel: string }
): string {
  const [y, m, d] = dateKey.split('-').map(Number);
  const date = new Date(y, m - 1, d);
  if (isSameDay(date, today)) return options.todayLabel;
  if (isSameDay(date, yesterday)) return options.yesterdayLabel;
  return formatDDMMMYYYY(date);
}

/** Compare two dates for sorting (newest first: b - a) */
export function compareByCreatedAt<T>(a: T, b: T, getDate: (t: T) => string | Date): number {
  return toDate(getDate(b)).getTime() - toDate(getDate(a)).getTime();
}
