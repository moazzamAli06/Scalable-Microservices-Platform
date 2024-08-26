// Augment the Cypress namespace to include type definitions for
// your custom command.
// Alternatively, can be defined in cypress/support/component.d.ts
// with a <reference path="./component" /> at the top of your spec.
import { mount } from 'cypress/angular'; // Import the 'mount' function from Cypress or another library. 
declare global {
  namespace Cypress {
    interface Chainable {
      mount: typeof mount;
    }
  }
}
