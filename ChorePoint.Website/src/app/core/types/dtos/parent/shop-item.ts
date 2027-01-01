import { AssignedKidToShopItem } from './assigned-kid-to-shop-item';
import { BaseShopItem } from '../common/shop-item';

export type ShopItem = BaseShopItem & {
  assignedKids: AssignedKidToShopItem[];
  createdAt: Date | null;
  updatedAt: Date | null;
};
