import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormArray, FormBuilder, FormGroup } from '@angular/forms';
import { NacinPlacanjaType } from '../../../../api-services/uplate/uplate-api.models';
import {
  ListOrdersWithItemsQueryDto,
  ListOrdersWithItemsQueryDtoItem
} from '../../../../api-services/orders/orders-api.models';
import { ToasterService } from '../../../../core/services/toaster.service';
import { OrdersApiService } from '../../../../api-services/orders/orders-api.service';
import { UplateApiService } from '../../../../api-services/uplate/uplate-api.service';

interface NacinPlacanja {
  id: NacinPlacanjaType;
  name: string;
}

@Component({
  selector: 'app-uplata-add',
  standalone: false,
  templateUrl: './uplata-add.component.html',
  styleUrl: './uplata-add.component.scss'
})
export class UplataAddComponent implements OnInit {
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private ordersApi = inject(OrdersApiService);
  private toaster = inject(ToasterService);
  private api= inject(UplateApiService);

  form: FormGroup;
  isSaving = false;
  isLoading = false;


  narudzbe: ListOrdersWithItemsQueryDto[] = [];
  selectedOrderItems: ListOrdersWithItemsQueryDtoItem[] = [];

  constructor() {
    this.form = this.fb.group({
      brojUplate: [''],
      orderId: [''],
      napomena: [''],
      items: this.fb.array([])
    });

    // Dodaj dvije pocetne stavke
    this.addItem();
    this.addItem();
  }

  ngOnInit(): void {
     this.ordersApi.listWithItems().subscribe({
      next: (response) => {
        this.narudzbe = response.items;
        console.log(response.items);
      },
      error: (err) => {
        this.toaster.error('Failed to load products');
        console.error('Load products error:', err);
      }
    })
    this.form.get('orderId')?.valueChanges.subscribe(val=>{
        this.onOrderChange(val);
      })

     
  }

  onOrderChange(orderId: number): void {
    const order = this.narudzbe.find(o => o.id === orderId);
    this.selectedOrderItems = order ? order.items : [];
    this.items.clear();
    if(order) {
      this.addItem();
    }
  }

  get items(): FormArray {
    return this.form.get('items') as FormArray;
  }

  addItem(): void {
    const itemGroup = this.fb.group({
      productId: [1],
      kolicina: [1],
      nacinPlacanja: ['']
    });
    this.items.push(itemGroup);
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
  }

  onCancel(): void {
    this.router.navigate(['/admin/uplate']);
  }

  onSubmit(): void {
    if(this.form.invalid || this.isSaving ||  this.isLoading) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving=true;
    const raw = this.form.getRawValue();
    const payload = {
      brojUplate: this.form.value.brojUplate,
      orderId: this.form.value.orderId,
      napomena: this.form.value.napomena,
      items: raw.items.map((ite:any)=>({
        productId: ite.productId,
        kolicina: ite.kolicina,
        nacinPlacanja: Number(ite.nacinPlacanja)
      }))
    }

  }
}
