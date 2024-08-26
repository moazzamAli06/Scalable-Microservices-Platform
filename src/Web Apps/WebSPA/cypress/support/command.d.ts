/// <reference types="cypress" />

declare namespace Cypress {
  interface Chainable {
    /**
     * Custom command to log in a user
     * @example cy.login()
     */
    login(): Chainable<AUTWindow>;

    /**
     * Custom command to set authentication session
     * @example cy.setAuthSession()
     */
    setAuthSession(): Chainable<void>;
  }
}