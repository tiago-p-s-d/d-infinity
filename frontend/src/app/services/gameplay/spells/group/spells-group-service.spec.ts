import { TestBed } from '@angular/core/testing';

import { SpellGroupService } from './spells-group-service';

describe('SpellGroupService', () => {
  let service: SpellGroupService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SpellGroupService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
