import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import {FakturaTip} from '../../../../../api-services/fakture/fakture-api.models';
import { ProductCategoriesApiService } from '../../../../../api-services/product-categories/product-categories-api.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { FaktureApiService } from '../../../../../api-services/fakture/fakture-api.service';

interface Tip {
  id: FakturaTip;
  name: string;
}

interface Kategorija {
  id: number;
  name: string;
}

@Component({
  selector: 'app-faktura-add',
  standalone: false,
  templateUrl: './faktura-add.component.html',
  styleUrl: './faktura-add.component.scss'
})
export class FakturaAddComponent {
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private categoriesApi = inject(ProductCategoriesApiService);
  private toaster = inject(ToasterService);
  private api = inject(FaktureApiService);

  form: FormGroup;
  isSaving = false;
  isLoading = false;

  tipovi: Tip[] = [
    { id: FakturaTip.Ulazna, name: 'Ulazna' },
    { id: FakturaTip.Izlazna, name: 'Izlazna' }
  ];

  //ispitni zadatak: zamjeniti hardkodirano sa API rezultatom

 
kategorije: any;

  constructor() {
    this.form = this.fb.group({
      brojRacuna: [''],
      tip: [''],
      note: [''],
      items: this.fb.array([])
    });
 this.categoriesApi.list().subscribe({
        next: (response) => {
          this.kategorije= response.items;
        },
        error: (err) => {
          this.toaster.error('Failed to load categories');
          console.error('Load categories error:', err);
        }
      });
    // Dodaj dvije početne stavke
    this.addItem();
    this.addItem();
  }

  get items(): FormArray {
    return this.form.get('items') as FormArray;
  }

  addItem(): void {
    const itemGroup = this.fb.group({
      productCategoryId: [''],
      productName: [''],
      quantity: [1]
    });
    this.items.push(itemGroup);
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
  }

  onCancel(): void {
    this.router.navigate(['/admin/fakture']);
  }

  onSubmit(): void {
    if (this.form.valid) {
      // TODO: Implementirati save logiku
      this.isSaving = true;

    const raw = this.form.getRawValue();
    const payload = {
      brojRacuna: this.form.value.brojRacuna,
      note: this.form.value.note,
      tip: this.form.value.tip,
      items: raw.items.map((item:any)=>({
        productName:item.productName,
        productCategoryId:item.productCategoryId,
        quantity: item.quantity
      }))
    }

    this.api.create(payload).subscribe({
      next: () => {
        this.isSaving = false;
        this.toaster.success('Faktura  uspješno kreirana');
        this.router.navigate(['/admin/fakture']);
      },
      error: (err) => {
        this.isSaving = false;
        this.toaster.error('Failed to update order');
        console.error('Update order error:', err);
      }
    });
      console.log('Form data:', this.form.value);
      this.router.navigate(['/admin/fakture']);
    }
  }
}
