import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProximasVisitas } from './proximas-visitas';

describe('ProximasVisitas', () => {
  let component: ProximasVisitas;
  let fixture: ComponentFixture<ProximasVisitas>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProximasVisitas],
    }).compileComponents();

    fixture = TestBed.createComponent(ProximasVisitas);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
