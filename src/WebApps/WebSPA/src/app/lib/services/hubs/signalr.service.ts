import { Injectable, OnDestroy } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '@env/environment';
import { storage } from '@lib/utils';

@Injectable({
  providedIn: 'root',
})
export class SignalrService implements OnDestroy {
  private networkHubConnection!: signalR.HubConnection;
  private notificationHubConnection!: signalR.HubConnection;

  constructor() { }

  // Start connection for Network Hub
  public startNetworkConnection(): void {
    const token = storage.getItem('appSession')?.accessToken;
    
    this.networkHubConnection = new signalR.HubConnectionBuilder()
      .withUrl(
        `${environment.API_BASE_URL}/net/networkHub`,
        {
          accessTokenFactory: () => token || '',
          transport: signalR.HttpTransportType.LongPolling
        }
      )
      .withAutomaticReconnect([0, 2000, 5000, 10000]) // Retry at increasing intervals
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.networkHubConnection
      .start()
      .then(() => {
        //console.log('Network Hub SignalR connection started.')
      })
      .catch(err => {
        //console.error('Error while starting Network Hub SignalR connection:', err)
      }
      );
  }

  // Start connection for Notification Hub
  public startNotificationConnection(): void {
    const token = storage.getItem('appSession')?.accessToken;

    this.notificationHubConnection = new signalR.HubConnectionBuilder()
      .withUrl(
        `${environment.API_BASE_URL}/notif/notificationHub`,
        {
          accessTokenFactory: () => token || '',
          transport: signalR.HttpTransportType.LongPolling
        }
      )
      .withAutomaticReconnect([0, 2000, 5000, 10000]) // Retry at increasing intervals
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.notificationHubConnection
      .start()
      .then(() => {

        //console.log('Notification Hub SignalR connection started.')
      }
      )
      .catch(err => {
        //console.error('Error while starting Notification Hub SignalR connection:', err)


      });
  }

  // Listener for Network Hub events
  public onNetworkEvent(eventName: string, callback: (...args: any[]) => void): void {
    if (!this.networkHubConnection) {
      return;
    }
    this.networkHubConnection.on(eventName, callback);
  }

  // Remove listener for Network Hub events
  public offNetworkEvent(eventName: string, callback?: (...args: any[]) => void): void {
    if (!this.networkHubConnection) {
      return;
    }
    if (callback) {
      this.networkHubConnection.off(eventName, callback);
    } else {
      this.networkHubConnection.off(eventName);
    }
  }

  // Listener for Notification Hub events
  public onNotificationEvent(eventName: string, callback: (...args: any[]) => void): void {
    if (!this.notificationHubConnection) {
      return;
    }
    this.notificationHubConnection.on(eventName, callback);
  }

  // Remove listener for Notification Hub events
  public offNotificationEvent(eventName: string, callback?: (...args: any[]) => void): void {
    if (!this.notificationHubConnection) {
      return;
    }
    if (callback) {
      this.notificationHubConnection.off(eventName, callback);
    } else {
      this.notificationHubConnection.off(eventName);
    }
  }

  // Stop Network Hub connection
  public stopNetworkConnection(): void {
    this.networkHubConnection
      .stop()
      .then(() => {
        // console.log('Network Hub SignalR connection stopped.')
      })
      .catch(err => {
        //console.error('Error while stopping Network Hub SignalR connection:', err)
      });
  }

  // Stop Notification Hub connection
  public stopNotificationConnection(): void {
    this.notificationHubConnection
      .stop()
      .then(() => {
        //console.log('Notification Hub SignalR connection stopped.')
      })
      .catch(err => {
        //console.error('Error while stopping Notification Hub SignalR connection:', err)
      });
  }
  ngOnDestroy(): void {
    this.stopNetworkConnection();
    this.stopNotificationConnection();
  }
}
