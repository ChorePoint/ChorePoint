import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { catchError, map, of, throwError } from 'rxjs';
import { ApiGetResponse } from '../../common/dtos/response';
import { KidShopItem } from '../../../types/dtos/kid/shop-item';
import { BaseShopItem } from '../../../types/dtos/common/shop-item';

@Injectable({ providedIn: 'root' })
export class ShopService {
  private http = inject(HttpClient);

  private baseUrl = '/api/shop';

  private _shopItems = signal<KidShopItem[]>([]);
  readonly shopItems = this._shopItems.asReadonly();

  constructor() {
    this.refresh();
  }

  refresh() {
    this.getShopItems().subscribe({
      next: (shopItems) => {
        this._shopItems.set(shopItems);
      },
      error: (err) => console.error('Failed to load shop items', err),
    });
  }

  getShopItems(kidId = '') {
    return this.http.get<ApiGetResponse<KidShopItem[]>>(`${this.baseUrl}/kid/${kidId}`).pipe(
      map((res) => res.data),
      catchError((err) => (err.status === 404 ? of([]) : throwError(() => err))),
    );
  }

  getShopItemById(shopItemId: number) {
    return this.http
      .get<ApiGetResponse<BaseShopItem>>(`${this.baseUrl}/${shopItemId}`)
      .pipe(map((res) => res.data));
  }

  purchase(shopItemId: number) {
    return this.http.post<ApiGetResponse<string>>(`${this.baseUrl}/buy/${shopItemId}`, {}).pipe(
      map((res) => res.data),
      catchError((err) => (err.status === 400 ? of() : throwError(() => err))),
    );
  }
}
