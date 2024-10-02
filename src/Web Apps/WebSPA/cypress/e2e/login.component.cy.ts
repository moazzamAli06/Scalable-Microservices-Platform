

describe('auth flow', () => {
  it('Succesfully redirect if no logged in', () => {
    cy.visit('http://localhost:4200/auth/login');
    const loginbtn = cy.get('/html/body/app-root/ng-component/main/div/form/app-button/button');
    loginbtn.click();
  });
});