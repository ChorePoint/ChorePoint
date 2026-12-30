import { FooterOption } from '../../../components/common/dashboard-footer-menu/footer-option';

export const DEFAULT_FOOTER_OPTIONS: FooterOption[] = [
  {
    routerLink: '/kid/home',
    icon: '🏠',
    label: 'Home',
  },
  {
    routerLink: '/kid/chores',
    icon: '📋',
    label: 'Chores',
  },
  {
    routerLink: '/kid/profile',
    icon: '✏️',
    label: 'Profile',
  },
  {
    routerLink: '/kid/settings',
    icon: '⚙️',
    label: 'Settings',
  },
];
