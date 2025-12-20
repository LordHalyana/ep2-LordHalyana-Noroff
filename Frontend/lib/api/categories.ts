import { apiGet } from '../api';
import { Category } from '../types';

/**
 * Get all appointment categories
 */
export async function getCategories(): Promise<Category[]> {
  return apiGet<Category[]>('/categories');
}

/**
 * Get a single category by ID
 */
export async function getCategory(id: number): Promise<Category> {
  return apiGet<Category>(`/categories/${id}`);
}
