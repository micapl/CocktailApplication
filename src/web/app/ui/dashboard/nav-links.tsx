'use client';

import {
  UserGroupIcon,
  HomeIcon,
  MagnifyingGlassIcon,
  Cog8ToothIcon,
  ArrowLeftEndOnRectangleIcon
} from '@heroicons/react/24/outline';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import clsx from 'clsx';

// Map of links to display in the side navigation.
// Depending on the size of the application, this would be stored in a database.
const links = [
  { name: 'Home', href: '/dashboard/home', icon: HomeIcon },
  {
    name: 'Search',
    href: '/dashboard/search',
    icon: MagnifyingGlassIcon,
  },
  { name: 'Social', href: '/dashboard/social', icon: UserGroupIcon },
  { name: 'Settings', href: '/dashboard/settings', icon: Cog8ToothIcon},
  { name: 'Log In', href: '/dashboard/login', icon: ArrowLeftEndOnRectangleIcon}
];

export default function NavLinks() {
  const pathname = usePathname();
  return (
    <>
      {links.map((link) => {
        const LinkIcon = link.icon;
        return (
          <Link
            key={link.name}
            href={link.href}
            className={clsx(
              'flex h-12 grow items-center justify-center gap-2 rounded-md p-3 text-sm  font-medium hover:bg-primary-hover md:flex-none md:justify-start md:p-2 md:px-3',
              {
                'bg-accent text-accent-fg hover:text-primary-fg': pathname === link.href,
                'bg-primary text-primary-fg': pathname !== link.href
              },
            )}
          >
            <LinkIcon className="w-6" />
            <p className="hidden md:block">{link.name}</p>
          </Link>
        );
      })}
    </>
  );
}
