import type { Roll } from '../api/types';

/** Startvy per roll – dit användaren dirigeras efter login (och från "/"). */
export function startvagForRoll(roll: Roll): string {
  switch (roll) {
    case 'Elektriker':
      return '/elektriker';
    case 'Support':
      return '/support';
    case 'Kvalitet':
      return '/kvalitet';
  }
}
