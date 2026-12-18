import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UltimosOrcamentos } from './ultimos-orcamentos';

describe('UltimosOrcamentos', () => {
  let component: UltimosOrcamentos;
  let fixture: ComponentFixture<UltimosOrcamentos>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UltimosOrcamentos],
    }).compileComponents();

    fixture = TestBed.createComponent(UltimosOrcamentos);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
