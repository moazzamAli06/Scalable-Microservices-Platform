const { defineConfig } = require("cypress");

module.exports = defineConfig({
  e2e: {
    setupNodeEvents(on, config) {
      // implement node event listeners here
    },
    specPattern: 'cypress/e2e/**/*.cy.{js,jsx,ts,tsx}',
  },
});
const { defineConfig } = require('cypress');

module.exports = defineConfig({
  component: {
    specPattern: 'cypress/component/**/*.spec.ts', // Pattern for your component spec files
    devServer: {
      framework: 'angular', // Use 'angular' as the framework
      bundler: 'webpack',   // 'webpack' bundler
    },
  },
});
