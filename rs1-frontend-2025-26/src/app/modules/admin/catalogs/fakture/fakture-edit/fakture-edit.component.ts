import { Component, inject, OnInit } from '@angular/core';
import { FaktureApiService } from '../../../../../api-services/fakture/fakture-api.service';
import { ProductCategoriesApiService } from '../../../../../api-services/product-categories/product-categories-api.service';
import { GetFakturaByIdQueryDtoItem, GetFakturaByIdQueryDto } from '../../../../../api-services/fakture/fakture-api.models';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { OrderStatusType } from '../../../../../api-services/orders/orders-api.models';
import { ListProductsQueryDto } from '../../../../../api-services/products/products-api.models';
import { DialogButton } from '../../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../../shared/services/dialog-helper.service';
import { ListProductCategoriesQueryDto } from '../../../../../api-services/product-categories/product-categories-api.model';

@Component({
  selector: 'app-fakture-edit',
  standalone: false,
  templateUrl: './fakture-edit.component.html',
  styleUrl: './fakture-edit.component.scss',
})
export class FaktureEditComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private ordersApi = inject(FaktureApiService);
  private productsApi = inject(ProductCategoriesApiService);
  private toaster = inject(ToasterService);
  private dialogHelper = inject(DialogHelperService);

  form!: FormGroup;
  isLoading = false;
  isSaving = false;
  orderId!: number;
  order?: GetFakturaByIdQueryDto;

  // Products list for dropdown
  availableProducts: ListProductCategoriesQueryDto[] = [];
  isLoadingProducts = false;

  ngOnInit(): void {
    this.orderId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.orderId || isNaN(this.orderId)) {
      this.toaster.error('Invalid order ID');
      this.router.navigate(['/admin/fakture']);
      return;
    }

    this.initForm();
    this.loadProducts();
    this.loadOrder();
  }

  private initForm(): void {
    this.form = this.fb.group({
      note: [''],
      brojRacuna: [''],
      tip: 1,
      items: this.fb.array([])
    });
  }

  get items(): FormArray {
    return this.form.get('items') as FormArray;
  }

  private loadOrder(): void {
    this.isLoading = true;

    this.ordersApi.getById(this.orderId).subscribe({
      next: (order) => {
        this.order = order;

       
        // Populate form
        this.form.patchValue({
          note: order.note || '',
          brojRacuna: order.brojRacuna,
          tip: order.tip || 1
        });

        // Populate items
        this.items.clear();
        console.log(order);
        order.items.forEach(item => {
          this.items.push(this.createItemFormGroup(item));
        });

        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.toaster.error('Failed to load order');
        console.error('Load order error:', err);
        this.router.navigate(['/admin/fakture']);
      }
    });
  }

  private loadProducts(): void {
    this.isLoadingProducts = true;

    this.productsApi.list().subscribe({
      next: (response) => {
        this.availableProducts = response.items;
        this.isLoadingProducts = false;
      },
      error: (err) => {
        this.isLoadingProducts = false;
        this.toaster.error('Failed to load products');
        console.error('Load products error:', err);
      }
    });
  }

  private createItemFormGroup(item?: any): FormGroup {
    const group = this.fb.group({
      id: [item?.id || 0],
      productCategoryId: [item?.productCategoryId || null, Validators.required],
      quantity: [item?.quantity || 1, [Validators.required, Validators.min(1)]],
      productName: [ item?.productName||'', [Validators.required]],
      
    });

 
    return group;
  }

  addItem(): void {
    this.items.push(this.createItemFormGroup());
  }

  removeItem(index: number): void {
    // Show warning if trying to remove all items
    if (this.items.length === 1) {
      this.dialogHelper.showWarning(
        'DIALOGS.TITLES.WARNING',
        'Da li ste sigurni da želite obrisati sve stavke? Narudžba će biti automatski otkazana.'
      ).subscribe(result => {
        if (result && result.button === DialogButton.YES) {
          this.items.removeAt(index);
        }
      });
    } else {
      this.items.removeAt(index);
    }
  }


 

  getProductName(productId: number): string {
    const product = this.availableProducts.find(p => p.id === productId);
    return product?.name || '';
  }

  onSubmit(): void {
    if (this.form.invalid || this.isSaving) {
      this.form.markAllAsTouched();
      return;
    }

    // Check if items array is empty
    if (this.items.length === 0) {
      this.dialogHelper.showWarning(
        'DIALOGS.TITLES.WARNING',
        'Narudžba nema stavki i biće automatski otkazana. Da li želite nastaviti?'
      ).subscribe(result => {
        if (result && result.button === DialogButton.YES) {
          this.performUpdate();
        }
      });
      return;
    }

    this.performUpdate();
  }

  private performUpdate(): void {
    this.isSaving = true;

    const raw = this.form.getRawValue();

    const payload={
      brojRacuna: this.form.value.brojRacuna,
      note: this.form.value.note,
      tip: Number(raw.tip),
      items: raw.items.map((item:any)=>({
        productName: item.productName,
        quantity: item.quantity,
        productCategoryId: item.productCategoryId
      }))
    }

    console.log(payload);

    this.ordersApi.update(this.orderId, payload).subscribe({
      next: () => {
        this.isSaving = false;
        this.toaster.success('Narudžba uspješno ažurirana');
        this.router.navigate(['/admin/fakture']);
      },
      error: (err) => {
        this.isSaving = false;
        this.toaster.error('Failed to update order');
        console.error('Update order error:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/fakture']);
  }
}
