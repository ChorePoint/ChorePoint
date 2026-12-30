import { FooterOption } from '../../../components/common/dashboard-footer-menu/footer-option';

export const DEFAULT_FOOTER_OPTIONS: FooterOption[] = [
  {
    routerLink: '/parent/home',
    icon: '📊',
    label: 'Dashboard',
  },
  {
    routerLink: '/parent/chores',
    icon: '📋',
    label: 'Chores',
  },
  {
    routerLink: '/parent/kids',
    icon: '👥',
    label: 'Kids',
  },
  {
    routerLink: '/parent/settings',
    icon: '⚙️',
    label: 'Settings',
  },
];
