import { ShopItem } from '../parent/shop-item';

export interface BaseShopItem {
  shopItemId: number;
  parentId: number;
  name: string;
  icon: string;
  description: string;
  cost: number;
  quantity: number;
  category: string;
}

export type ShopItemCard = ShopItem & { assignedKidsString: string };
