import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { LoginCreds, RegisterCreds, User } from '../../types/user';
import { tap } from 'rxjs';
import { LikesService } from './likes-service';
import { environment } from '../../environments/environment';
import { PresenceService } from './presence-service';
import { HubConnectionState } from '@microsoft/signalr';

@Injectable({
  providedIn: 'root',
})
export class AccountService {
  private http = inject(HttpClient);
  private likesService = inject(LikesService);
  private presenceService = inject(PresenceService);
  private baseUrl = environment.apiUrl;
  public currentUser = signal<User | null>(null);

  register(creds: RegisterCreds) {
    return this.http
      .post<User>(this.baseUrl + 'account/register', creds, { withCredentials: true })
      .pipe(
        tap((user) => {
          this.setCurrentUser(user);
          this.startRefreshTokenTimer();
        }),
      );
  }

  login(creds: LoginCreds) {
    return this.http
      .post<User>(this.baseUrl + 'account/login', creds, { withCredentials: true })
      .pipe(
        tap((user) => {
          this.setCurrentUser(user);
          this.startRefreshTokenTimer();
        }),
      );
  }

  refreshToken() {
    return this.http.post<User>(
      this.baseUrl + 'account/refresh-token',
      {},
      { withCredentials: true },
    );
  }

  startRefreshTokenTimer() {
    setInterval(
      () => {
        this.refreshToken().subscribe({
          next: (user) => {
            this.setCurrentUser(user);
          },
          error: () => {
            this.logout();
          },
        });
      },
      5 * 60 * 1000, // 5 minutes
    );
  }

  setCurrentUser(user: User) {
    user.roles = this.getRolesFromToken(user);
    this.currentUser.set(user);
    this.likesService.getLikeIds();
    if (this.presenceService.hubConnection?.state !== HubConnectionState.Connected) {
      this.presenceService.createHubConnection(user);
    }
  }

  logout() {
    this.http.post(this.baseUrl + 'account/logout', {}, { withCredentials: true }).subscribe({
      next: () => {
        localStorage.removeItem('filters');
        this.currentUser.set(null);
        this.likesService.clearLikeIds();
        this.presenceService.stopHubConnection();
      },
    });
  }

  private getRolesFromToken(user: User): string[] {
    const token = user.token.split('.')[1];
    const decodedPayload = atob(token);
    const parsedPayload = JSON.parse(decodedPayload);
    return Array.isArray(parsedPayload.role) ? parsedPayload.role : [parsedPayload.role];
  }
}
