class IdentityUserOnboardedIntegrationEvent {
    constructor(id, userId, email, subscriptionPlan) {
        this.id = id;
        this.userId = userId;
        this.email = email;
        this.subscriptionPlan = subscriptionPlan;
    }
}

module.exports = IdentityUserOnboardedIntegrationEvent;
