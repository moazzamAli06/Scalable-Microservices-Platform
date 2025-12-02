/* eslint-disable indent */
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';
import { InterestResponse, UserInterestResponse, UserProfile, UserProfileResponse, CompanyResponse } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { storage } from '@lib/utils';
import { BehaviorSubject, catchError, Observable, of, tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  userSubject = new BehaviorSubject<UserProfile | null>(null);
  user$ = this.userSubject.asObservable();
  constructor(private http: HttpClient) {}

  saveUserInterests(userId: string, userInterests: string[]): Observable<InterestResponse> {
    return this.http.put<InterestResponse>(
      `${environment.API_BASE_URL}/us/UserInterest/${userId}/interests`,
      userInterests,
    );
  }

  getUserInterests(userId: string): Observable<UserInterestResponse> {
    return this.http.get<UserInterestResponse>(`${environment.API_BASE_URL}/us/UserInterest/user/${userId}`);
  }

  updateProfile(userId: string, profile: UserProfile): Observable<UserProfileResponse> {
    const _profile = {
      ...profile,
      id: userId,
    };
    return this.http.put<UserProfileResponse>(`${environment.API_BASE_URL}/us/User/${userId}`, _profile).pipe(
      tap(response => {
        if (response.success) {
          this.userSubject.next(response.data as unknown as UserProfile);
        }
      }),
    );
  }

  getUserProfileInfo(userId: string, forceCall: boolean = false): Observable<ApiResponse<UserProfile>> {
    if (this.userSubject.value && !forceCall) {
      return of({
        success: true,
        data: this.userSubject.value,
      } as ApiResponse<UserProfile>);
    }
    return this.http.get<ApiResponse<UserProfile>>(`${environment.API_BASE_URL}/us/user/${userId}`).pipe(
      tap(response => {
        if (response.success) {
          this.userSubject.next(response.data);
        }
      }),
    );
  }

  getOtherUserProfile(userId: string): Observable<UserProfileResponse> {
    return this.http.get<UserProfileResponse>(`${environment.API_BASE_URL}/us/user/${userId}`).pipe(
      catchError(error => {
        console.error('Error fetching user profile:', error);
        return of(null as unknown as UserProfileResponse); // Fallback in case of error
      }),
    );
  }

  getUserProfile(userId: string): Observable<UserProfileResponse> {
    // Otherwise, fetch data from the API and cache it
    return this.http.get<UserProfileResponse>(`${environment.API_BASE_URL}/agg/userprofile/${userId}`).pipe(
      tap(userData => this.userSubject.next(userData.data.userInfo)), // Cache data
      catchError(error => {
        console.error('Error fetching user profile:', error);
        return of(null as unknown as UserProfileResponse); // Fallback in case of error
      }),
    );
  }

  getUserPublicProfile(userId: string): Observable<UserProfileResponse> {
    return this.http
      .get<UserProfileResponse>(
        `${environment.API_BASE_URL}/agg/userprofile/currentUserId/${storage.getUserId()}/userId/${userId}`,
      )
      .pipe(
        catchError(error => {
          console.error('Error fetching user public profile:', error);
          return of(null as unknown as UserProfileResponse); // Fallback in case of error
        }),
      );
  }

  getUserSimplePublicProfile(userId: string): Observable<UserProfileResponse> {
    return this.http
      .get<UserProfileResponse>(
        `${
          environment.API_BASE_URL
        }/agg/userprofile/simplePublic/currentUserId/${storage.getUserId()}/userId/${userId}`,
      )
      .pipe(
        catchError(error => {
          console.error('Error fetching user public profile:', error);
          return of(null as unknown as UserProfileResponse); // Fallback in case of error
        }),
      );
  }

  getUserCompanies(userId: string, pageNumber: number, pageSize: number): Observable<CompanyResponse> {
    let params = new HttpParams()
      .set('userId', userId)
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<CompanyResponse>(`${environment.API_BASE_URL}/agg/userprofile`, { params });
  }

  updateProfileWithImage(userId: string, file: File): Observable<UserProfileResponse> {
    const formData = new FormData();

    // Append profile data to the FormData object
    formData.append('userId', userId);
    // Append the image file
    if (file) {
      formData.append('image', file, file.name);
    }

    return this.http
      .post<UserProfileResponse>(`${environment.API_BASE_URL}/us/User/updateprofileimage/${userId}`, formData)
      .pipe(
        tap(response => {
          // Update the image in the current user state
          const currentUser = this.userSubject.value;
          if (currentUser) {
            this.userSubject.next({
              ...currentUser,
              imageUrl: response.data as unknown as string,
            });
          }
        }),
      );
  }

  removeProfileImage(userId: string): Observable<ApiResponse<UserProfileResponse>> {
    return this.http
      .delete<ApiResponse<UserProfileResponse>>(`${environment.API_BASE_URL}/us/user/removeimage/${userId}`)
      .pipe(
        tap(response => {
          // Update the image in the current user state
          const currentUser = this.userSubject.value;
          if (currentUser && response) {
            this.userSubject.next({
              ...currentUser,
              imageUrl: null,
            });
          }
        }),
      );
  }

  updateProfileFieldVisibility(
    userId: string,
    field: number,
    status: number,
  ): Observable<ApiResponse<UserProfileResponse>> {
    const _data = {
      userId: userId,
      sensitiveProfileFields: field,
      status: status,
    };
    return this.http
      .put<ApiResponse<UserProfileResponse>>(
        `${environment.API_BASE_URL}/us/User/profilefieldvisibility/${userId}`,
        _data,
      )
      .pipe(
        tap(response => {
          if (response.success) {
            const currentUser = this.userSubject.value;
            if (currentUser) {
              switch (field) {
                case SensitiveProfileFields.Email:
                  currentUser.emailVisibility = status;
                  break;
                case SensitiveProfileFields.PhoneNumber:
                  currentUser.phoneNumberVisibility = status;
                  break;
                case SensitiveProfileFields.ProfileImage:
                  currentUser.profileImageVisibility = status;
                  break;
                case SensitiveProfileFields.UserInterests:
                  currentUser.userInterestVisibility = status;
                  break;
              }
              this.userSubject.next({
                ...currentUser,
              });
            }
          }
        }),
      );
  }

  setDefaultCompany(userId: string, companyId: string | null): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(
      `${environment.API_BASE_URL}/us/user/setDefaultCompany/${userId}`,
      { userId, companyId }
    );
  }

  deleteUser(userId: string): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${environment.API_BASE_URL}/us/User/${userId}`);
  }
}
