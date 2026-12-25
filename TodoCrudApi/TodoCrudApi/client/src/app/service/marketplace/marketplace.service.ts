import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import * as signalR from '@microsoft/signalr';
import { Observable, Subject } from 'rxjs';

export interface Category {
  id: number;
  name: string;
  slug: string;
}
export interface Location {
  id: number;
  locationName: string;
  slug: string;
}





export interface Listing {
  id: number;
  title: string;
  description: string;
  price: number;
  condition: string;
  //location: string;
  status: string;
  createdAtUtc: string;
  locationName: string;
  categoryName: string;
  sellerName: string;
  sellerId: number;
}

export interface ListingMessage {
  id: number;
  listingId: number;
  senderId: number;
  body: string;
  sentAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class MarketplaceService {
  private readonly baseUrl = 'http://localhost:5021';
  private hubConnection?: signalR.HubConnection;

  listingCreated$ = new Subject<Listing>();
  listingUpdated$ = new Subject<{ id: number; status: string }>();
  messageReceived$ = new Subject<ListingMessage>();

  constructor(private http: HttpClient) {}

  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.baseUrl}/api/listings/categories`);
  }


  getLocations(): Observable<Location[]> {
    return this.http.get<Location[]>(`${this.baseUrl}/api/listings/locations`);
  }




  getListings(filters?: { q?: string; categoryId?: number; locationId?: number; maxPrice?: number }): Observable<Listing[]> {
    let params = new HttpParams();
    if (filters?.q) params = params.set('q', filters.q);
    if (filters?.categoryId) params = params.set('categoryId', filters.categoryId);
    if (filters?.locationId) params = params.set('locationId', filters.locationId);
    if (filters?.maxPrice) params = params.set('maxPrice', filters.maxPrice);
    return this.http.get<Listing[]>(`${this.baseUrl}/api/listings`, { params });
  }

  createListing(payload: {
    title: string;
    description: string;
    price: number;
    condition: string;
    //location: string;
    locationId: number;
    categoryId: number;
    sellerId: number;
  }): Observable<Listing> {
    return this.http.post<Listing>(`${this.baseUrl}/api/listings`, payload);
  }

  markSold(id: number): Observable<{ id: number; status: string }> {
    return this.http.patch<{ id: number; status: string }>(`${this.baseUrl}/api/listings/${id}/sold`, {});
  }

  getMessages(listingId: number): Observable<ListingMessage[]> {
    return this.http.get<ListingMessage[]>(`${this.baseUrl}/api/listings/${listingId}/messages`);
  }

  sendMessage(listingId: number, payload: { senderId: number; body: string }): Observable<ListingMessage> {
    return this.http.post<ListingMessage>(`${this.baseUrl}/api/listings/${listingId}/messages`, payload);
  }

  async connectHub(): Promise<void> {
    if (this.hubConnection) return;

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.baseUrl}/hubs/listings`)
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ListingCreated', (listing: Listing) => this.listingCreated$.next(listing));
    this.hubConnection.on('ListingUpdated', (update: { id: number; status: string }) => this.listingUpdated$.next(update));
    this.hubConnection.on('MessageReceived', (msg: ListingMessage) => this.messageReceived$.next(msg));

    await this.hubConnection.start();
  }

  async joinListingRoom(listingId: number): Promise<void> {
    if (this.hubConnection?.state === signalR.HubConnectionState.Connected) {
      await this.hubConnection.invoke('JoinListingRoom', listingId);
    }
  }
}
