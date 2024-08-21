/* eslint-disable @typescript-eslint/no-unsafe-assignment */
import { addDynamicIconSelectors } from '@iconify/tailwind';

const TAILWIND_PLUGINS = [
  require('@tailwindcss/aspect-ratio'),
  require('@tailwindcss/forms'),
  require('@tailwindcss/typography'),
];

const CUSTOM_PLUGINS = [addDynamicIconSelectors()];

/** @type {import('tailwindcss').Config} */
export default {
  content: ['./src/**/*.{html,ts}', './projects/**/*.{html,ts}'],
  darkMode: 'class',
  theme: {
    screens: {
      sm: '480px',
      md: '768px',
      lg: '976px',
      xl: '1440px',
    },
    fontFamily: {
      display: ['Poppins', 'sans-serif'],
      body: ['Poppins', 'sans-serif'],
    },
    container: {
      center: true,
      padding: '1.5rem',
    },
    extend: {
      colors: {
        transparent: 'transparent',
        primary: '#204c93',
        secondary: '#AD9F7E',
        dark: '#202020',
        white: '#ffffff',
        blue: '#1fb6ff',
        purple: '#7e5bef',
        light: '#f7f7f7',
        pink: '#ff49db',
        orange: '#ff7849',
        green: '#13ce66',
        yellow: '#ffc82c',
        grayDark: '#626365',
        gray: '#8492a6',
        grayLight: '#f7f7f7',
        zinc: '#1e293b',
      },
    },
  },
  plugins: [...TAILWIND_PLUGINS, ...CUSTOM_PLUGINS],
};
