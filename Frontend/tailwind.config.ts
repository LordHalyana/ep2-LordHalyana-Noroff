import type { Config } from "tailwindcss";

const config: Config = {
  content: [
    "./pages/**/*.{js,ts,jsx,tsx,mdx}",
    "./components/**/*.{js,ts,jsx,tsx,mdx}",
    "./app/**/*.{js,ts,jsx,tsx,mdx}",
  ],
  theme: {
    extend: {
      colors: {
        // Dark theme based on #242424
        dark: {
          DEFAULT: '#242424',
          lighter: '#2d2d2d',
          darker: '#1a1a1a',
          border: '#404040',
          'border-light': '#505050',
          input: '#333333',
        },
      },
    },
  },
  plugins: [],
};

export default config;
