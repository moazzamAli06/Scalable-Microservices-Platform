# API Security Updates - Client Implementation Guide

## Overview
This document outlines the critical security updates made to the Promentum microservices APIs and provides implementation guidance for mobile apps and other client applications.

## Security Issue Addressed
**Critical Vulnerability**: Previously, many API endpoints accepted `userId` as a parameter, allowing authenticated users to manipulate the `userId` to access or modify other users' data.

**Solution**: All user identity is now securely extracted from JWT claims (`User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)`) instead of accepting `userId` as a parameter.

## API Changes Summary

### 1. UserManagement Service

#### CompanyController
- **Before**: `GET /api/company/{id:guid}/userId/{userId:guid}`
- **After**: `GET /api/company/{id:guid}`
- **Before**: `GET /api/user/{userId:guid}/company`
- **After**: `GET /api/user/companies`
- **New**: `POST /api/company/{companyId}/claim` (for company claiming)

#### UserInterestController
- **Before**: `GET /api/userinterest/user/{userId:guid}`
- **After**: `GET /api/userinterest/user/interests`
- **Before**: `PUT /api/userinterest/{userId:guid}`
- **After**: `PUT /api/userinterest`
- **Before**: `PUT /api/userinterest/{userId:guid}/interests`
- **After**: `PUT /api/userinterest/interests`
- **Before**: `DELETE /api/userinterest/{userId:guid}`
- **After**: `DELETE /api/userinterest`

#### UserController
- **Before**: `POST /api/user/updateProfileImage/{userId}`
- **After**: `POST /api/user/updateProfileImage`
- **Before**: `DELETE /api/user/removeImage/{userId}`
- **After**: `DELETE /api/user/removeImage`

#### UserGroupController
- **Before**: `GET /api/usergroup/user/{userId}`
- **After**: `GET /api/usergroup/user/groups`
- **Before**: `PUT /api/usergroup/{userId}`
- **After**: `PUT /api/usergroup`
- **Before**: `DELETE /api/usergroup/{userId}`
- **After**: `DELETE /api/usergroup`

#### CompanyIndustryController
- **Before**: `DELETE /api/companyindustry/{userId}/{IndustryId}`
- **After**: `DELETE /api/companyindustry/{IndustryId}`

### 2. Network Service

#### ConnectController
- **Before**: `GET /api/connect/{userId:guid}`
- **After**: `GET /api/connect/connections`

#### InvitationRequestController
- **Before**: `GET /api/invitationrequest/user/{userId:guid}`
- **After**: `GET /api/invitationrequest/user/invitations`
- **Before**: `PUT /api/invitationrequest/{userId:guid}`
- **After**: `PUT /api/invitationrequest`
- **Before**: `DELETE /api/invitationrequest/{userId:guid}`
- **After**: `DELETE /api/invitationrequest/{senderId:guid}`

#### UserController
- **Before**: `GET /api/user/{userId}`
- **After**: `GET /api/user/search`
- **Before**: `GET /api/user/{userId}/connectedUsers`
- **After**: `GET /api/user/connectedUsers`
- **Before**: `GET /api/user/currentUserId/{currentUserId}/userId/{userId}`
- **After**: `GET /api/user/connection-status/{userId}`
- **Before**: `GET /api/user/{userId}/unconnected-users`
- **After**: `GET /api/user/unconnected-users`

#### AdvisorController
- **Before**: `POST /api/advisor/{userId}/assign-advisor/{advisorId}`
- **After**: `POST /api/advisor/assign-advisor/{advisorId}`
- **Before**: `POST /api/advisor/{userId}/revoke-advisor`
- **After**: `POST /api/advisor/revoke-advisor`
- **Before**: `GET /api/advisor/{userId}/entrepreneurs`
- **After**: `GET /api/advisor/entrepreneurs`
- **Before**: `GET /api/advisor/{userId}/uncontacted-entrepreneurs`
- **After**: `GET /api/advisor/uncontacted-entrepreneurs`
- **Before**: `GET /api/advisor/{userId}/assigned-users`
- **After**: `GET /api/advisor/assigned-users`

### 3. HttpAggregator Gateway (BFF)

#### NetworkController
- **Before**: `GET /api/network/{userId:guid}`
- **After**: `GET /api/network`
- **Before**: `GET /api/network/{userId:guid}/connectedUsers`
- **After**: `GET /api/network/connectedUsers`
- **Before**: `GET /api/network/{userId:guid}/unconnectedUsers`
- **After**: `GET /api/network/unconnectedUsers`

#### AdvisorController
- **Before**: `GET /api/advisor/{userId}/entrepreneurs`
- **After**: `GET /api/advisor/entrepreneurs`
- **Before**: `GET /api/advisor/{userId}/uncontacted-entrepreneurs`
- **After**: `GET /api/advisor/uncontacted-entrepreneurs`
- **Before**: `GET /api/advisor/{userId}/assigned-users`
- **After**: `GET /api/advisor/assigned-users`

#### NotificationController
- **Before**: `GET /api/notification/{userId:guid}`
- **After**: `GET /api/notification`

#### UserProfileController
- **Before**: `GET /api/userprofile/{userId:guid}`
- **After**: `GET /api/userprofile`
- **Before**: `GET /api/userprofile` (companies)
- **After**: `GET /api/userprofile/companies`
- **Before**: `GET /api/userprofile/currentUserId/{currentUserId}/userId/{userId}`
- **After**: `GET /api/userprofile/public-profile/{userId}`
- **Before**: `GET /api/userprofile/simplePublic/currentUserId/{currentUserId}/userId/{userId}`
- **After**: `GET /api/userprofile/simple-public-profile/{userId}`

#### CompanyController
- **Before**: `GET /api/company/{companyId}` (with currentUserId parameter)
- **After**: `GET /api/company/{companyId}` (currentUserId extracted from JWT)

### 4. Notification Service

#### NotificationController
- **Before**: `GET /api/notification?userId={userId}&pageNumber={pageNumber}&pageSize={pageSize}`
- **After**: `GET /api/notification?pageNumber={pageNumber}&pageSize={pageSize}`

## Client Implementation Requirements

### 1. Authentication Headers
Ensure all API requests include the JWT token in the Authorization header:

```http
Authorization: Bearer <your-jwt-token>
```

### 2. Updated API Endpoints
Update all client applications to use the new endpoint URLs as listed above.

### 3. Request Body Changes
For endpoints that previously took `userId` in the URL, ensure the request body contains the `userId` field where required:

#### Example: UserInterest Update
**Before:**
```http
PUT /api/userinterest/{userId}
Content-Type: application/json

{
  "interestIds": ["guid1", "guid2"]
}
```

**After:**
```http
PUT /api/userinterest
Content-Type: application/json
Authorization: Bearer <jwt-token>

{
  "userId": "extracted-from-jwt",
  "interestIds": ["guid1", "guid2"]
}
```

### 4. Error Handling
Implement proper error handling for the new security responses:

- **401 Unauthorized**: When JWT token is missing or invalid
- **400 Bad Request**: When userId mismatch occurs
- **500 Internal Server Error**: For unexpected errors

### 5. Mobile App Implementation Examples

#### React Native / Flutter Example
```javascript
// Before - UserInterest Update
const updateUserInterest = async (userId, interestIds) => {
  const response = await fetch(`/api/userinterest/${userId}`, {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({ interestIds })
  });
  return response.json();
};

// After - UserInterest Update
const updateUserInterest = async (interestIds) => {
  const response = await fetch('/api/userinterest', {
    method: 'PUT',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`
    },
    body: JSON.stringify({ 
      userId: getUserIdFromToken(token), // Extract from JWT
      interestIds 
    })
  });
  return response.json();
};

// Before - Network Data (HttpAggregator)
const getNetworkData = async (userId, query, pageNumber, pageSize) => {
  const response = await fetch(`/agg/network/${userId}?query=${query}&pageNumber=${pageNumber}&pageSize=${pageSize}`, {
    headers: {
      'Authorization': `Bearer ${token}`
    }
  });
  return response.json();
};

// After - Network Data (HttpAggregator)
const getNetworkData = async (query, pageNumber, pageSize) => {
  const response = await fetch(`/agg/network?query=${query}&pageNumber=${pageNumber}&pageSize=${pageSize}`, {
    headers: {
      'Authorization': `Bearer ${token}`
    }
  });
  return response.json();
};

// Before - Notifications (HttpAggregator)
const getNotifications = async (userId, pageNumber, pageSize) => {
  const response = await fetch(`/agg/notification/${userId}?pageNumber=${pageNumber}&pageSize=${pageSize}`, {
    headers: {
      'Authorization': `Bearer ${token}`
    }
  });
  return response.json();
};

// After - Notifications (HttpAggregator)
const getNotifications = async (pageNumber, pageSize) => {
  const response = await fetch(`/agg/notification?pageNumber=${pageNumber}&pageSize=${pageSize}`, {
    headers: {
      'Authorization': `Bearer ${token}`
    }
  });
  return response.json();
};
```

#### iOS Swift Example
```swift
// Before - UserInterest Update
func updateUserInterest(userId: String, interestIds: [String]) {
    let url = URL(string: "\(baseURL)/api/userinterest/\(userId)")!
    var request = URLRequest(url: url)
    request.httpMethod = "PUT"
    request.setValue("Bearer \(jwtToken)", forHTTPHeaderField: "Authorization")
    request.setValue("application/json", forHTTPHeaderField: "Content-Type")
    
    let body = ["interestIds": interestIds]
    request.httpBody = try? JSONSerialization.data(withJSONObject: body)
    
    URLSession.shared.dataTask(with: request) { data, response, error in
        // Handle response
    }.resume()
}

// After - UserInterest Update
func updateUserInterest(interestIds: [String]) {
    let url = URL(string: "\(baseURL)/api/userinterest")!
    var request = URLRequest(url: url)
    request.httpMethod = "PUT"
    request.setValue("Bearer \(jwtToken)", forHTTPHeaderField: "Authorization")
    request.setValue("application/json", forHTTPHeaderField: "Content-Type")
    
    let userId = extractUserIdFromToken(jwtToken) // Extract from JWT
    let body = ["userId": userId, "interestIds": interestIds]
    request.httpBody = try? JSONSerialization.data(withJSONObject: body)
    
    URLSession.shared.dataTask(with: request) { data, response, error in
        // Handle response
    }.resume()
}

// Before - Network Data (HttpAggregator)
func getNetworkData(userId: String, query: String?, pageNumber: Int, pageSize: Int) {
    let url = URL(string: "\(baseURL)/agg/network/\(userId)?query=\(query ?? "")&pageNumber=\(pageNumber)&pageSize=\(pageSize)")!
    var request = URLRequest(url: url)
    request.setValue("Bearer \(jwtToken)", forHTTPHeaderField: "Authorization")
    
    URLSession.shared.dataTask(with: request) { data, response, error in
        // Handle response
    }.resume()
}

// After - Network Data (HttpAggregator)
func getNetworkData(query: String?, pageNumber: Int, pageSize: Int) {
    let url = URL(string: "\(baseURL)/agg/network?query=\(query ?? "")&pageNumber=\(pageNumber)&pageSize=\(pageSize)")!
    var request = URLRequest(url: url)
    request.setValue("Bearer \(jwtToken)", forHTTPHeaderField: "Authorization")
    
    URLSession.shared.dataTask(with: request) { data, response, error in
        // Handle response
    }.resume()
}

// Before - Notifications (HttpAggregator)
func getNotifications(userId: String, pageNumber: Int, pageSize: Int) {
    let url = URL(string: "\(baseURL)/agg/notification/\(userId)?pageNumber=\(pageNumber)&pageSize=\(pageSize)")!
    var request = URLRequest(url: url)
    request.setValue("Bearer \(jwtToken)", forHTTPHeaderField: "Authorization")
    
    URLSession.shared.dataTask(with: request) { data, response, error in
        // Handle response
    }.resume()
}

// After - Notifications (HttpAggregator)
func getNotifications(pageNumber: Int, pageSize: Int) {
    let url = URL(string: "\(baseURL)/agg/notification?pageNumber=\(pageNumber)&pageSize=\(pageSize)")!
    var request = URLRequest(url: url)
    request.setValue("Bearer \(jwtToken)", forHTTPHeaderField: "Authorization")
    
    URLSession.shared.dataTask(with: request) { data, response, error in
        // Handle response
    }.resume()
}
```

#### Android Kotlin Example
```kotlin
// Before - UserInterest Update
fun updateUserInterest(userId: String, interestIds: List<String>) {
    val url = "$baseURL/api/userinterest/$userId"
    val request = Request.Builder()
        .url(url)
        .put(JSONObject().apply {
            put("interestIds", JSONArray(interestIds))
        }.toString().toRequestBody("application/json".toMediaType()))
        .addHeader("Authorization", "Bearer $jwtToken")
        .build()
    
    client.newCall(request).enqueue(callback)
}

// After - UserInterest Update
fun updateUserInterest(interestIds: List<String>) {
    val url = "$baseURL/api/userinterest"
    val userId = extractUserIdFromToken(jwtToken) // Extract from JWT
    val request = Request.Builder()
        .url(url)
        .put(JSONObject().apply {
            put("userId", userId)
            put("interestIds", JSONArray(interestIds))
        }.toString().toRequestBody("application/json".toMediaType()))
        .addHeader("Authorization", "Bearer $jwtToken")
        .build()
    
    client.newCall(request).enqueue(callback)
}

// Before - Network Data (HttpAggregator)
fun getNetworkData(userId: String, query: String?, pageNumber: Int, pageSize: Int) {
    val url = "$baseURL/agg/network/$userId?query=${query ?: ""}&pageNumber=$pageNumber&pageSize=$pageSize"
    val request = Request.Builder()
        .url(url)
        .get()
        .addHeader("Authorization", "Bearer $jwtToken")
        .build()
    
    client.newCall(request).enqueue(callback)
}

// After - Network Data (HttpAggregator)
fun getNetworkData(query: String?, pageNumber: Int, pageSize: Int) {
    val url = "$baseURL/agg/network?query=${query ?: ""}&pageNumber=$pageNumber&pageSize=$pageSize"
    val request = Request.Builder()
        .url(url)
        .get()
        .addHeader("Authorization", "Bearer $jwtToken")
        .build()
    
    client.newCall(request).enqueue(callback)
}

// Before - Notifications (HttpAggregator)
fun getNotifications(userId: String, pageNumber: Int, pageSize: Int) {
    val url = "$baseURL/agg/notification/$userId?pageNumber=$pageNumber&pageSize=$pageSize"
    val request = Request.Builder()
        .url(url)
        .get()
        .addHeader("Authorization", "Bearer $jwtToken")
        .build()
    
    client.newCall(request).enqueue(callback)
}

// After - Notifications (HttpAggregator)
fun getNotifications(pageNumber: Int, pageSize: Int) {
    val url = "$baseURL/agg/notification?pageNumber=$pageNumber&pageSize=$pageSize"
    val request = Request.Builder()
        .url(url)
        .get()
        .addHeader("Authorization", "Bearer $jwtToken")
        .build()
    
    client.newCall(request).enqueue(callback)
}
```

## JWT Token Utilities

### Extract User ID from JWT Token
Implement utility functions to extract user ID from JWT tokens:

#### JavaScript/TypeScript
```javascript
function getUserIdFromToken(token) {
    try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        return payload.sub || payload.userId || payload.nameid;
    } catch (error) {
        console.error('Error parsing JWT token:', error);
        return null;
    }
}
```

#### Swift
```swift
func extractUserIdFromToken(_ token: String) -> String? {
    let parts = token.components(separatedBy: ".")
    guard parts.count == 3 else { return nil }
    
    let payload = parts[1]
    let paddedPayload = payload.padding(toLength: ((payload.count + 3) / 4) * 4, withPad: "=", startingAt: 0)
    
    guard let data = Data(base64Encoded: paddedPayload),
          let json = try? JSONSerialization.jsonObject(with: data) as? [String: Any] else {
        return nil
    }
    
    return json["sub"] as? String ?? json["userId"] as? String ?? json["nameid"] as? String
}
```

#### Kotlin
```kotlin
fun extractUserIdFromToken(token: String): String? {
    return try {
        val parts = token.split(".")
        if (parts.size != 3) return null
        
        val payload = parts[1]
        val paddedPayload = payload.padEnd(((payload.length + 3) / 4) * 4, '=')
        val decodedBytes = Base64.getDecoder().decode(paddedPayload)
        val jsonString = String(decodedBytes)
        
        val jsonObject = JSONObject(jsonString)
        jsonObject.optString("sub").takeIf { it.isNotEmpty() }
            ?: jsonObject.optString("userId").takeIf { it.isNotEmpty() }
            ?: jsonObject.optString("nameid").takeIf { it.isNotEmpty() }
    } catch (e: Exception) {
        Log.e("JWT", "Error parsing token", e)
        null
    }
}
```

## Testing Checklist

### 1. Authentication Tests
- [ ] Verify JWT token is included in all requests
- [ ] Test with invalid/expired tokens
- [ ] Test with missing Authorization header

### 2. Endpoint Tests
- [ ] Test all updated endpoints with new URLs
- [ ] Verify request body contains userId where required
- [ ] Test error responses (401, 400, 500)

### 3. Security Tests
- [ ] Verify users cannot access other users' data
- [ ] Test with manipulated userId in request body
- [ ] Verify proper error messages for unauthorized access

## Migration Timeline

### Phase 1: Backend Updates (Completed)
- ✅ All .NET microservices updated (UserManagement, Network, Notification)
- ✅ HttpAggregator Gateway (BFF) updated
- ✅ Security vulnerabilities fixed
- ✅ New endpoints deployed
- ✅ JWT-based authentication implemented across all services

### Phase 2: Client Updates (In Progress)
- [ ] Update mobile applications
- [ ] Update web applications (WebSPA)
- [ ] Update any other client applications
- [ ] Update API documentation

### Phase 3: Testing & Validation
- [ ] End-to-end testing
- [ ] Security testing
- [ ] Performance testing
- [ ] User acceptance testing

## Support & Questions

For questions or issues related to these API changes:
1. Check the API documentation for the latest endpoint specifications
2. Review the error logs for detailed error messages
3. Contact the development team for clarification on specific implementations

## Notes

- All changes maintain backward compatibility in terms of functionality
- The security improvements are transparent to end users
- Performance impact is minimal (JWT parsing is very fast)
- These changes align with industry security best practices

---

**Last Updated**: December 2024
**Version**: 2.0
**Status**: Backend Complete - Client Implementation Required

