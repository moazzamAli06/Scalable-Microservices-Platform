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
    fontFamily: {
      display: ['Poppins', 'sans-serif'],
      body: ['Poppins', 'sans-serif'],
    },
    container: {
      center: true,
      padding: '1rem',
    },
    extend: {
      colors: {
        transparent: 'transparent',
        primary: '#014f98',
        accent: '#193C74',
        lightAccent: '#F2F4F9',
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
        borderGray: '#8A8E95',
        borderGrayDatePicker: '#70707080',
        primaryAlert: '#CEDEF7', //  blue
        secondayAlert: '#E5E1D8', // gold
        dangerAlert: '#EFC3C6', //Red
        successAlert: '#C4E2C8', // Green
        infoAlert: '#F3F3F3', // Grey
        lightBlue: '#E5F2FF', // light Blue
        lightBlueCard: '#5793F21A', // Light Blue Card
        red: '#ED4A4A', // Red
        redbg: '#F0142F', // Red Background
        lightRed: '#ED4A4A29', // Light Red
        darkGreen: '#3A983A', // Dark Green
        lightGreen: '#3A983A29', // Light Green
        graishBlue: '#E6EBF5', // Graish Blue
        lightBlueCardEcosystem: '#EEF4FE', // Light Blue Card for Ecosystem
        disabledBackground: '#D9D9D9', // Disabled Background
        grayblack: '#707070',
        redButton: '#E63946', // Red Button
        selectedBlue: '#5793F2', // Selected Blue
        lightestGray: '#d3d3d3',
        hoverBlue: '#2F69C6'
      },
      fontSize: {
        // override the default 'text-sm'
        xs: ['0.625rem', { lineHeight: '0.875rem' }], 
        sm: ['0.75rem', { lineHeight: '1rem' }],
        md: ['0.875rem', { lineHeight: '1.25rem' }],
      },
    },
  },
  plugins: [...TAILWIND_PLUGINS, ...CUSTOM_PLUGINS],
};
