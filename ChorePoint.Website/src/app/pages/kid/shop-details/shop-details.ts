import { Component, inject, OnInit, signal } from '@angular/core';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { Chore } from '../../../core/types/dtos/parent/chore';
import { BaseShopItem } from '../../../core/types/dtos/common/shop-item';
import { ShopService } from '../../../core/services/kid/shop/shop.service';
import { KidShopItem } from '../../../core/types/dtos/kid/shop-item';
import { LoadingEmoji } from '../../../components/common/loading-emoji/loading-emoji';
import { LoadingScreen } from '../../common/loading-screen/loading-screen';
import { ActivatedRoute, Router } from '@angular/router';
import { faArrowLeft } from '@fortawesome/free-solid-svg-icons';
import { KidIdentityService } from '../../../core/services/kid/identity/kid-identity.service';

@Component({
  selector: 'app-kid-shop-details',
  imports: [FontAwesomeModule, LoadingEmoji, LoadingScreen],
  templateUrl: './shop-details.html',
  styleUrl: './shop-details.scss',
})
export class KidShopDetails implements OnInit {
  private shopService = inject(ShopService);
  private kidService = inject(KidIdentityService);

  private route = inject(ActivatedRoute);
  private router = inject(Router);

  vm = {
    identity: this.kidService.identity,
    shopItem: signal<BaseShopItem | null>(null),
    loading: signal(false),
    submitted: signal(false),
  };

  backArrow = faArrowLeft;

  ngOnInit() {
    this.initShopItem();
  }

  private initShopItem() {
    const id = this.getShopItemIdFromRoute();
    if (id) this.loadShopItem(id);
  }

  private getShopItemIdFromRoute(): number | null {
    const shopItemId = this.route.snapshot.paramMap.get('id');
    return shopItemId ? +shopItemId : null;
  }

  private loadShopItem(id: number) {
    this.shopService.getShopItemById(id).subscribe({
      next: (shopItem) => this.vm.shopItem.set(shopItem),
    });
  }

  canPurchase() {
    return (
      this.vm.shopItem() != null &&
      this.vm.shopItem()!.quantity > 0 &&
      this.vm.identity().spendablePoints >= this.vm.shopItem()!.cost
    );
  }

  backToDashboard() {
    this.router.navigate(['/kid/shop']);
  }

  purchase() {
    this.vm.loading.set(true);

    this.shopService.purchase(this.vm.shopItem()!.shopItemId).subscribe({
      next: () => {
        this.initShopItem();
        this.kidService.refresh();
        this.vm.loading.set(false);
      },
      error: () => {
        this.vm.loading.set(false);
      },
    });
  }
}
