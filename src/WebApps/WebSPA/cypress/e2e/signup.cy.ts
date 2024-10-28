describe('Signup Page Test', () => {
  
    // Test case 1: Check if the signup page loads successfully
    it('should successfully load the signup page', () => {
      cy.visit('http://localhost:4200/');  // Change to your website’s login URL
      cy.get('h1').should('contain', 'Sign in');  // Verify that the login page contains a heading like "Sign Up"
        cy.get('.font-semibold.text-primary.underline').click();
        cy.get('h1').should('contain', 'Sign up');
    });
});


 // Test case 2: Simulate user signup
 it('should allow a user to sign up', () => {
    cy.visit('http://localhost:4200/auth/signup?plan=Entrepreneur-free');
    //cy.get('.font-semibold.text-primary.underline').click();
    // Generate a random email and name using the current timestamp to ensure uniqueness
    const randomEmail = `user_${Date.now()}@yop.com`;
    
    // Generate a random name using Math.random()
  const randomName = `User_${Math.random().toString(36).substring(2, 7)}`; // Generates a random name like "User_abcde"
    
    // Fill out the signup form
    
    cy.get('#name').type(randomName);  // Replace with your actual input field selectors
    //cy.get('#company').type('abcpvt');
    cy.get('#email').type(randomEmail);
    cy.get('#password').type('Password123!');
    cy.get('#confirmPassword').type('Password123!');
    cy.get('#link-checkbox').click();
    // Submit the signup form
    cy.get('button[type="submit"]').click();  // Replace with the correct selector for the submit button
    cy.get('h1').should('contain', 'Share your interests with us!');
    // Verify that the user is redirected to the welcome/dashboard page
    //cy.url().should('include', '/welcome');  // Replace '/welcome' with the actual redirection URL for successful signups
    //cy.get('h1').should('contain', 'Welcome, John!');  // Check that a welcome message appears
  });

  // Test case 3: Check for validation errors if any required fields are left blank
  it('should display validation errors for missing fields', () => {
    cy.visit('http://localhost:4200/auth/signup?plan=Entrepreneur-free');
//http://localhost:4200/auth/signup
    // Try to submit without filling out any fields
    cy.get('button[type="submit"]').click();

    // Verify validation errors
    cy.get("app-input[formcontrolname='name'] small[class='block font-medium']").should('contain', 'This field is missing');  
    cy.get("app-input[formcontrolname='email'] small[class='block font-medium']").should('contain', 'This field is missing');  
    cy.get("app-input[formcontrolname='password'] small[class='block font-medium']").should('contain', 'This field is missing');  
    cy.get("app-input[formcontrolname='confirmPassword'] small[class='block font-medium']").should('contain', 'This field is missing');  
    cy.get("small[class='font-medium']").should('contain', 'You must accept the terms and conditions.');  


});

