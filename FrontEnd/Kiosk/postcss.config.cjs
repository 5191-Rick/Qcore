const postcssImport = require('postcss-import');
const tailwindPostcss = require('@tailwindcss/postcss');

module.exports = {
  plugins: [
    postcssImport,
    tailwindPostcss,
  ],
};
