export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      keyframes: {
        marquee: {
          '0%': { transform: 'translateX(100%)' },
          '100%': { transform: 'translateX(-100%)' },
        },
        flash: {
          '0%, 100%': { backgroundColor: 'white' },
          '50%': { backgroundColor: 'orange' },
        },
      },
      animation: {
        marquee: 'marquee 15s linear infinite',
        flash: 'flash 1s ease-in-out infinite',
      },
    },
  },
  plugins: [],
};

