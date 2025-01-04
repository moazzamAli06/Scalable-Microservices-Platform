import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NetworktabComponent } from './networktab.component';

describe('NetworktabComponent', () => {
  let component: NetworktabComponent;
  let fixture: ComponentFixture<NetworktabComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NetworktabComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(NetworktabComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
