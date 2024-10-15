describe('Login Page Tests', () => {

    // Test case 1: Verify the login page loads successfully
    it('should load the login page', () => {
      cy.visit('http://localhost:4200/auth/login'); // place with the  login page URL
      cy.get('h1').should('contain', 'Sign in'); // Verify that the page has a heading like "Sig in"
      cy.get('#email').should('be.visible'); // Check if username input is visible
      cy.get('#password').should('be.visible'); // Check if password input is visible
      cy.get('button[type="submit"]').should('be.visible'); // Check if login button is visible
    });
  
    // Test case 2: Perform a successful login
    it('should allow a user to log in successfully', () => {
      cy.visit('http://localhost:4200/auth/login');
   
    

      // Fill in the login form with valid credentials
      cy.get('#email').type('tyt@yopmail.com'); // Replace with actual valid username
      cy.get('#password').type('P@ssw0rd'); // Replace with actual valid password
  
      // Submit the form
      cy.get('button[type="submit"]').click();
  
      // Verify successful login by checking redirection or dashboard content
      //cy.url().should('include', '/dashboard'); // Replace '/dashboard' with the actual path after login
      cy.get('h1').should('contain', 'Home'); // Verify that a welcome message is displayed
    });
  
    // Test case 3: Handle invalid login credentials
    it('should display an error for invalid credentials', () => {
      cy.visit('http://localhost:4200/auth/login');
  
      // Fill in the form with invalid credentials
      cy.get('#email').type('tpt@yopmail.com');
      cy.get('#password').type('invalid-password');
  
      // Submit the form
      cy.get('button[type="submit"]').click();
  
      // Verify that an error message is shown
      cy.get('.ml-3') // Replace with the actual selector for the error message
        .should('be.visible')
        .and('contain', 'Username or password is incorrect');
    });
  
    // Test case 4: Validate required fields
    it('should show validation errors when fields are left empty', () => {
      cy.visit('http://localhost:4200/auth/login');
  
      // Submit the form without filling in the fields
      cy.get('button[type="submit"]').click();
  
      // Verify validation messages for both fields
      cy.get('app-input[formcontrolname="email"] small[class="block font-medium"]') // Replace with actual selector for username error message
        .should('contain', 'This field is missing');
      cy.get('app-input[formcontrolname="password"] small[class="block font-medium"]') // Replace with actual selector for password error message
        .should('contain', 'This field is missing');
    });
  
    // Test case 5: Password visibility toggle
    it('should toggle the visibility of the password', () => {
      cy.visit('http://localhost:4200/auth/login');
  
      // Type a password
      cy.get('#password').type('password123');
  
      // Check if password is hidden by default
      cy.get('#password').should('have.attr', 'type', 'password');
  
      // Click on the show password button (replace with actual selector)
      cy.get('#eye-slash').click();
  
      // Check if the password is visible
      cy.get('#password').should('have.attr', 'type', 'text');
    });
  });
  