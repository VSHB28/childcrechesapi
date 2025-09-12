# Two-Step Registration API Documentation

## Overview
The registration process is split into multiple steps to ensure email/phone verification before account creation:

1. **Initiate Registration** - Submit basic info and receive OTP
2. **Validate OTP** - Verify the OTP sent via email or SMS
3. **Complete Registration** - Provide additional details and create the account

## API Endpoints

### 1. Initiate Registration
**POST** `/api/Registration/initiate`

**Purpose**: Start the registration process and send OTP

**Request Body**:
```json
{
  "email": "user@example.com",
  "username": "johndoe",
  "phoneNumber": "+1234567890",
  "password": "securepassword123",
  "otpMethod": "email" // or "sms"
}
```

**Response**:
```json
{
  "success": true,
  "message": "Registration initiated successfully",
  "data": {
    "message": "OTP sent successfully via email",
    "email": "user@example.com",
    "otpMethod": "email",
    "expiresAt": "2025-09-12T10:20:00Z"
  },
  "statusCode": 200
}
```

### 2. Validate OTP
**POST** `/api/Registration/validate-otp`

**Purpose**: Verify the OTP sent to email or phone

**Request Body**:
```json
{
  "email": "user@example.com",
  "otp": "123456"
}
```

**Response**:
```json
{
  "success": true,
  "message": "OTP validated successfully",
  "data": {
    "message": "OTP validated successfully. You can now complete your registration.",
    "email": "user@example.com",
    "isValidated": true
  },
  "statusCode": 200
}
```

### 3. Complete Registration
**POST** `/api/Registration/complete`

**Purpose**: Finalize registration and create user account

**Request Body**:
```json
{
  "email": "user@example.com",
  "partnerId": 1,
  "roleId": 2
}
```

**Response**:
```json
{
  "success": true,
  "message": "Registration completed successfully",
  "data": {
    "userId": 123,
    "partnerId": 1,
    "roleId": 2,
    "username": "johndoe",
    "email": "user@example.com",
    "isEmailVerified": true,
    "mobileNumber": "+1234567890",
    "isMobileVerified": true,
    "isActive": true,
    "createdOn": "2025-09-12T10:15:00Z",
    "modifiedOn": null
  },
  "statusCode": 200
}
```

## Additional Endpoints

### Get Registration Status
**GET** `/api/Registration/status/{email}`

Check the current status of a pending registration.

### Resend OTP
**POST** `/api/Registration/resend-otp`

Resend OTP if the previous one expired or wasn't received.

**Request Body**:
```json
{
  "email": "user@example.com",
  "otpMethod": "email" // or "sms"
}
```

### Cancel Registration
**DELETE** `/api/Registration/cancel/{email}`

Cancel a pending registration and remove from temporary table.

## Registration Flow

```
1. User submits initial registration form
   ↓
2. System validates email/phone not already registered
   ↓
3. Creates entry in tblpendingregistrationid table
   ↓
4. Generates and sends OTP via email or SMS
   ↓
5. User receives OTP and submits for validation
   ↓
6. System validates OTP and marks as verified
   ↓
7. User provides additional details (partner, role)
   ↓
8. System creates user in tblusers table
   ↓
9. Removes entry from tblpendingregistrationid table
   ↓
10. Sends welcome email
```

## Database Tables

### tblpendingregistrationid (Temporary Storage)
- Stores incomplete registrations
- Contains OTP for verification
- Automatically cleaned up after completion or expiry

### tblusers (Main User Table)
- Only validated users are stored here
- Contains complete user information
- Used for authentication and authorization

## OTP Configuration
- **Expiry Time**: 10 minutes
- **Length**: 6 digits
- **Methods**: Email and SMS
- **Development Mode**: OTPs are logged to console instead of actually sending

## Error Handling
- Duplicate email validation
- OTP expiry checking
- Automatic cleanup of expired registrations
- Comprehensive error messages for each step

## Security Features
- Password hashing with salt
- OTP-based verification
- Time-limited registration process
- Secure temporary storage
