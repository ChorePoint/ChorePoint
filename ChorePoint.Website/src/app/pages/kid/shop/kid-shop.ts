import { Component, inject } from '@angular/core';
import { Header } from '../../../components/common/header/header';
import { KidSelectorHeader } from '../../../components/parent/chores/kid-selector-header/kid-selector-header';
import { LoadingScreen } from '../../common/loading-screen/loading-screen';
import { ActivatedRoute } from '@angular/router';
import { ShopService } from '../../../core/services/kid/shop/shop.service';
import { KidShopCard } from '../../../components/kid/shop-card/shop-card';

@Component({
  selector: 'app-kid-shop',
  templateUrl: './kid-shop.html',
  styleUrl: './kid-shop.scss',
  imports: [Header, KidSelectorHeader, LoadingScreen, KidShopCard],
})
export class KidShop {
  private shopService = inject(ShopService);

  private route = inject(ActivatedRoute);

  loading = true;

  vm = {
    shopItems: this.shopService.shopItems,
  };
}
